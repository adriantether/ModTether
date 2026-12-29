using System;
using System.Globalization;
using System.Windows.Forms;
using ModTether.Core.EasyEdits;

namespace ModTether.Forms
{
    /// <summary>The boxes with an item's name and numbers, the same on every page that has them. It fills them in, and reads what was typed.</summary>
    internal class ItemBoxes
    {
        public TextBox Name, Damage, Extra, Radiation, Value, Weight;
        /// <summary>These say what the boxes are, and are used in what's said about a mistake.</summary>
        public Label DamageLabel, ExtraLabel;

        private readonly IEasyEdits _edits;

        public ItemBoxes(IEasyEdits edits)
        {
            _edits = edits;
        }

        public static string Write(float number)
        {
            return Math.Round(number, 3).ToString(CultureInfo.CurrentCulture);
        }

        /// <param name="values">What to put in them, or null to clear them.</param>
        public void Fill(ItemValues values)
        {
            Name.Text = values?.Name ?? "";
            Damage.Text = values?.Damage.ToString() ?? "";
            Extra.Text = values?.Extra?.ToString() ?? "";
            Radiation.Text = values?.Radiation?.ToString() ?? "";
            Value.Text = values?.Value.ToString() ?? "";
            Weight.Text = values == null ? "" : Write(values.Weight);
        }

        /// <summary>Null if something in the boxes can't be used.</summary>
        /// <param name="item">The one that they're for.</param>
        /// <param name="filled">What Fill put in them.</param>
        public ItemValues Read(EasyItem item, ItemValues filled, out string problem)
        {
            bool isArmour = item.Type == ItemType.Armour;
            int extra = 0, radiation = 0, value = 0;
            problem = !int.TryParse(Damage.Text.Trim(), out int damage) ? DamageLabel.Text + " has to be a whole number, such as 25."
                : item.ExtraName != null && !int.TryParse(Extra.Text.Trim(), out extra) ? ExtraLabel.Text + " has to be a whole number, such as 25."
                : isArmour && !int.TryParse(Radiation.Text.Trim(), out radiation) ? "Radiation protection has to be a whole number, such as 25."
                : !int.TryParse(Value.Text.Trim(), out value) ? "Value has to be a whole number of caps, such as 50."
                : null;
            // With a dot or a comma, whichever the user is used to.
            float weight = 0;
            if (problem == null && !float.TryParse(Weight.Text.Trim().Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out weight))
                problem = "Weight has to be a number, such as 3.5.";
            if (problem != null)
                return null;
            var values = new ItemValues
            {
                Name = Name.Text.Trim(),
                Damage = damage,
                Extra = item.ExtraName == null ? (int?)null : extra,
                Radiation = isArmour ? radiation : (int?)null,
                Value = value,
                // What is on the screen may be rounded, so it only counts if it was changed.
                Weight = Weight.Text.Trim() == Write(filled.Weight) ? filled.Weight : weight
            };
            problem = _edits.Check(values);
            return problem == null ? values : null;
        }
    }
}
