using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using ModTether.Core.Looks;

namespace ModTether.Forms
{
    /// <summary>
    /// An item in 3D in a picture box, that can be turned with the mouse, and painted by clicking its pieces. The colours go in the parts of the item's
    /// ItemLook. It can also show the original in a second box, from the same side.
    /// </summary>
    internal class PieceCanvas
    {
        private const float PerPixel = 0.6f; // Degrees that it turns.
        private const int MostTilt = 80;
        private const int Slip = 4; // How far a click may move and still be a click.

        private readonly PictureBox _box, _original;
        private readonly ILooks _looks;
        private readonly ColourRow _brush;
        private readonly Func<LookColours> _colours;
        private readonly Action _changed;
        private readonly LookAngle _angle = new LookAngle { Turn = 25, Tilt = 10 };
        private readonly Stack<Action> _undo = new Stack<Action>();
        private ItemLook _look;
        private LookScene _scene;
        private LookDrawing _drawing;
        private LookPiece? _over;
        private Point? _pressed;
        private Point _last;
        private bool _turning;

        /// <summary>True if the last click was on a piece that had that colour already.</summary>
        public bool WasSame { get; private set; }

        /// <summary>True to paint only the patch that's clicked, and not all of the piece.</summary>
        public bool IsPatch;

        /// <summary>False to only look at it.</summary>
        public bool CanPaint;

        /// <param name="original">Where to show what it looks like now, or null.</param>
        /// <param name="brush">Where the user picks the colour for a piece. Null if it can't be painted.</param>
        /// <param name="colours">The colours for all that isn't painted by itself. Null for as it is.</param>
        /// <param name="changed">What to do after the user painted something.</param>
        public PieceCanvas(PictureBox box, PictureBox original, ILooks looks, ColourRow brush, Func<LookColours> colours, Action changed)
        {
            _box = box;
            _original = original;
            _looks = looks;
            _brush = brush;
            _colours = colours;
            _changed = changed;
            box.SizeMode = PictureBoxSizeMode.StretchImage;
            box.MouseDown += (sender, e) => _pressed = _last = e.Location;
            box.MouseMove += (sender, e) => Move(e.Location);
            box.MouseUp += (sender, e) => Release(e.Location);
            box.MouseLeave += (sender, e) => Light(null);
            box.MouseEnter += (sender, e) => LeaveList();
            box.Resize += (sender, e) => Redraw();
            box.FindForm().MouseWheel += (sender, e) =>
            {
                if (box.ClientRectangle.Contains(box.PointToClient(Control.MousePosition)))
                    Zoom(e.Delta);
            };
        }

        /// <summary>With a list selected, the wheel would go through that instead, and choose another item.</summary>
        private void LeaveList()
        {
            Form form = _box.FindForm();
            if (form.ActiveControl is ComboBox)
                form.ActiveControl = null;
        }

        public bool HasScene
        {
            get { return _scene != null && _scene.Count > 0; }
        }

        public bool CanUndo
        {
            get { return _undo.Count > 0; }
        }

        /// <param name="scene">Null for nothing.</param>
        public void Show(ItemLook look, LookScene scene)
        {
            if (look != _look)
                _undo.Clear();
            _look = look;
            _scene = scene;
            _drawing = null;
            _over = null;
            if (scene == null)
                Clear();
            else
                Redraw();
        }

        /// <summary>Lets go of the pictures.</summary>
        public void Clear()
        {
            LookPictures.Put(_box, null);
            if (_original != null)
                LookPictures.Put(_original, null);
        }

        /// <summary>While it turns it has to be quick, and once it's still it's drawn at twice the size, which makes the edges smooth.</summary>
        public void Redraw()
        {
            if (_scene == null || _box.Width < 1 || _box.Height < 1)
                return;
            int sharp = _turning ? 1 : 2;
            _drawing = _looks.Draw(_scene, _colours(), _angle, _box.Width * sharp, _box.Height * sharp, _turning ? null : _over);
            LookPictures.Put(_box, _drawing);
            if (_original != null)
                LookPictures.Put(_original, _looks.Draw(_scene, null, _angle, _original.Width * sharp, _original.Height * sharp, null));
        }

        /// <param name="turn">0 for the front, and 180 for the back.</param>
        public void Turn(float turn)
        {
            _angle.Turn = turn;
            _angle.Tilt = 0;
            _angle.Zoom = 1;
            Redraw();
        }

        /// <summary>Shows the other side, from just as close.</summary>
        public void TurnRound()
        {
            _angle.Turn = (_angle.Turn + 180) % 360;
            Redraw();
        }

        private void Zoom(int by)
        {
            _angle.Zoom = Math.Max(0.6f, Math.Min(5, _angle.Zoom * (by > 0 ? 1.15f : 1 / 1.15f)));
            Redraw();
        }

        // ---------------------------------------------------------------- the mouse

        private LookPiece? PieceAt(Point place)
        {
            return _drawing == null ? null : _drawing.PieceAt(place.X * _drawing.Width / Math.Max(1, _box.Width), place.Y * _drawing.Height / Math.Max(1, _box.Height));
        }

        private void Move(Point place)
        {
            if (_pressed == null)
            {
                LookPiece? piece = CanPaint ? PieceAt(place) : null;
                _box.Cursor = piece == null ? Cursors.Default : IsPatch ? Cursors.Cross : Cursors.Hand;
                Light(IsPatch ? null : piece);
                return;
            }
            _turning |= Math.Abs(place.X - _pressed.Value.X) > Slip || Math.Abs(place.Y - _pressed.Value.Y) > Slip;
            if (!_turning)
                return;
            _angle.Turn = (_angle.Turn + (place.X - _last.X) * PerPixel) % 360;
            _angle.Tilt = Math.Max(-MostTilt, Math.Min(MostTilt, _angle.Tilt + (place.Y - _last.Y) * PerPixel));
            _last = place;
            Redraw();
        }

        private void Release(Point place)
        {
            bool isClick = _pressed != null && !_turning;
            _pressed = null;
            _turning = false;
            LookPiece? piece = CanPaint && isClick ? PieceAt(place) : null;
            if (piece != null)
                Paint(IsPatch ? _looks.FindPatch(piece.Value) : piece.Value);
            Redraw();
        }

        private void Light(LookPiece? piece)
        {
            if (piece == null ? _over == null : _over != null && piece.Value.IsSame(_over.Value))
                return;
            _over = piece;
            Redraw();
        }

        // ---------------------------------------------------------------- painting

        private void Paint(LookPiece piece)
        {
            Dictionary<int, Color?> pieces = piece.Part.Pieces;
            bool had = pieces.TryGetValue(piece.Number, out Color? old);
            WasSame = _brush.IsBack ? !had : had && old == _brush.Colour;
            if (WasSame)
            {
                _changed();
                WasSame = false;
                return;
            }
            _undo.Push(() =>
            {
                if (had)
                    pieces[piece.Number] = old;
                else
                    pieces.Remove(piece.Number);
            });
            if (_brush.IsBack)
                pieces.Remove(piece.Number);
            else
                pieces[piece.Number] = _brush.Colour;
            _over = null; // So that the new colour shows as it is.
            _changed();
        }

        /// <summary>Call this before a change to the colours, so that Undo can take it back.</summary>
        /// <param name="undo">What to put back besides the pieces, or null.</param>
        public void Remember(Action undo = null)
        {
            Dictionary<LookPart, Dictionary<int, Color?>> old = Keep(_look);
            _undo.Push(() =>
            {
                PutBack(old);
                undo?.Invoke();
            });
        }

        /// <summary>Asks before painting is lost. True to go ahead.</summary>
        /// <param name="question">What is about to happen, such as Undo all your painting?</param>
        /// <param name="go">The words for going ahead.</param>
        public static bool Confirm(Form page, ItemLook look, string question, string go)
        {
            int pieces = look.Parts.Sum(p => p.Pieces.Count);
            string lines = Environment.NewLine + Environment.NewLine;
            return ThemedMessage.Confirm(page, question + lines + (pieces == 0 ? "The colours you gave it" : pieces == 1 ? "The piece you painted, and any other colour you gave it," : "The " + pieces + " pieces you painted, and any other colour you gave it,")
                + " will be gone." + lines + "Not sure? Keep your painting, and have another look.", page.Text, go, "Keep my painting", isCancelFirst: true); // So that Enter keeps it.
        }

        /// <summary>For when the change didn't happen after all.</summary>
        public void Forget()
        {
            _undo.Pop();
        }

        /// <summary>Takes the colour off every piece. Call Remember first.</summary>
        public void TakeOffAll()
        {
            foreach (LookPart part in _look.Parts)
                part.Pieces.Clear();
        }

        public void Undo()
        {
            _undo.Pop()();
            Redraw();
            _changed();
        }

        public static Dictionary<LookPart, Dictionary<int, Color?>> Keep(ItemLook look)
        {
            return look.Parts.ToDictionary(p => p, p => new Dictionary<int, Color?>(p.Pieces));
        }

        public static void PutBack(Dictionary<LookPart, Dictionary<int, Color?>> pieces)
        {
            foreach (KeyValuePair<LookPart, Dictionary<int, Color?>> part in pieces)
            {
                part.Key.Pieces.Clear();
                foreach (KeyValuePair<int, Color?> piece in part.Value)
                    part.Key.Pieces[piece.Key] = piece.Value;
            }
        }
    }
}
