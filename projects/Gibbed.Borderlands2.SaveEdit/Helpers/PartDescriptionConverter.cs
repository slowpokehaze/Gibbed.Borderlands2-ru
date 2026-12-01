/* Display-only converter for weapon part tooltips.
 *
 * Shows a short Russian description of the selected weapon part
 * (stat effects from the RU wiki part tables) when hovering the part
 * combo boxes in the weapon editor. Descriptions live in
 * Russian Names.json (section "PartDescriptions").
 *
 * The bound value is usually the raw asset path (SelectedItem), but a
 * human-readable label (e.g. "Ствол (Джейкобс)") typed or shown in the
 * combo box is also resolved through a reverse lookup.
 * Returns null when no description exists so no tooltip is shown.
 */

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Data;
using Gibbed.Borderlands2.GameInfo;

namespace Gibbed.Borderlands2.SaveEdit.Helpers
{
    public class PartDescriptionConverter : IValueConverter
    {
        private static Dictionary<string, string> _ByDisplayName;
        private static readonly object _Lock = new object();

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var text = value as string;
            if (string.IsNullOrEmpty(text) == true)
            {
                return null;
            }

            // direct lookup: value is the raw asset path
            var description = RussianNames.GetTranslation("PartDescriptions", text);
            if (string.IsNullOrEmpty(description) == false)
            {
                return description;
            }

            // reverse lookup: value is a display label such as "Ствол (Джейкобс)"
            var byDisplayName = GetByDisplayName();
            if (byDisplayName != null &&
                byDisplayName.TryGetValue(text, out var assetPath) == true)
            {
                return RussianNames.GetTranslation("PartDescriptions", assetPath);
            }

            return null;
        }

        private static Dictionary<string, string> GetByDisplayName()
        {
            if (_ByDisplayName != null)
            {
                return _ByDisplayName;
            }

            lock (_Lock)
            {
                if (_ByDisplayName != null)
                {
                    return _ByDisplayName;
                }

                var section = RussianNames.GetSection("PartDescriptions");
                if (section == null)
                {
                    return null;
                }

                var map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                foreach (var kv in section)
                {
                    if (map.ContainsKey(kv.Key) == true)
                    {
                        continue;
                    }

                    try
                    {
                        var display = AssetDisplayNameConverter.GetPartDisplay(kv.Key);
                        if (string.IsNullOrEmpty(display) == false &&
                            map.ContainsKey(display) == false)
                        {
                            map.Add(display, kv.Key);
                        }
                    }
                    catch
                    {
                        // a malformed path must never break the tooltip
                    }
                }

                _ByDisplayName = map;
                return map;
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotSupportedException();
        }
    }
}
