using System;
using System.Collections.Generic;
using System.Linq;

namespace ModTether.Core.EasyEdits
{
    /// <summary>
    /// A recipe for making something at a chemistry station, in the Utility list. It has the same six fields, in the same order, as the plain
    /// recipes that the game has there itself. To change what it costs, change Parts, and Cost to match.
    /// </summary>
    internal static class RecipeRecord
    {
        public const string Type = "COBJ";
        public const string Cost = "4 steel, 2 screws and 2 adhesive";

        // These are all in the main game.
        private const uint Station = 0x102158, Utility = 0x6980C;
        private static readonly KeyValuePair<uint, uint>[] Parts =
        {
            new KeyValuePair<uint, uint>(0x1FABD, 4), // Steel
            new KeyValuePair<uint, uint>(0x3D294, 2), // Screws
            new KeyValuePair<uint, uint>(0x1FAA5, 2)  // Adhesive
        };

        /// <param name="game">Where the main game is in the plugin's list of masters.</param>
        /// <param name="makes">The number of the weapon.</param>
        public static PluginRecord New(uint id, int game, uint makes, string insideName)
        {
            uint first = (uint)game << 24;
            return new PluginRecord
            {
                Type = Type,
                Id = id,
                Version = PluginFile.CurrentVersion,
                Fields = new List<PluginField>
                {
                    new PluginField("EDID", PluginText.Encode(insideName)),
                    new PluginField("FVPA", Parts.SelectMany(p => BitConverter.GetBytes(first | p.Key).Concat(BitConverter.GetBytes(p.Value))).ToArray()),
                    new PluginField("CNAM", BitConverter.GetBytes(makes)),
                    new PluginField("BNAM", BitConverter.GetBytes(first | Station)),
                    new PluginField("FNAM", BitConverter.GetBytes(first | Utility)),
                    new PluginField("INTV", new byte[] { 1, 0, 0, 0 }) // It makes one.
                }
            };
        }

        /// <summary>The number of what it makes, or 0.</summary>
        public static uint Makes(PluginRecord record)
        {
            PluginField makes = record.Find("CNAM");
            return makes == null || makes.Data.Length != 4 ? 0 : BitConverter.ToUInt32(makes.Data, 0);
        }

        public static void SetMakes(PluginRecord record, uint id)
        {
            record.Find("CNAM").Data = BitConverter.GetBytes(id);
        }
    }
}
