/* Display-only converter for weapon part tooltips.
 *
 * Shows a short Russian description of the selected weapon part
 * (stat effects from the RU wiki part tables) when hovering the part
 * combo boxes in the weapon editor. Descriptions live in
 * Russian Names.json (section "PartDescriptions").
 * Returns null when no description exists so no tooltip is shown.
 */

using System;
using System.Globalization;
using System.Windows.Data;
using Gibbed.Borderlands2.GameInfo;

namespace Gibbed.Borderlands2.SaveEdit.Helpers
{
    public class PartDescriptionConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var path = value as string;
            if (string.IsNullOrEmpty(path) == true)
            {
                return null;
            }

            var text = RussianNames.GetTranslation("PartDescriptions", path);
            if (string.IsNullOrEmpty(text) == true)
            {
                return null;
            }

            return text;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotSupportedException();
        }
    }
}
