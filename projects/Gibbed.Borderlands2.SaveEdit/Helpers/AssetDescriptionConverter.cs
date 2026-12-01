/* Display-only converter for asset descriptions.
 *
 * Shows a short Russian description of the selected weapon balance
 * (unique/legendary weapon features) when the balance is picked in the
 * weapon editor. Descriptions live in Russian Names.json
 * (section "WeaponBalanceDescriptions"). Returns an empty string when
 * no description exists so the UI element can collapse itself.
 */

using System;
using System.Globalization;
using System.Windows.Data;
using Gibbed.Borderlands2.GameInfo;

namespace Gibbed.Borderlands2.SaveEdit.Helpers
{
    public class AssetDescriptionConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var path = value as string;
            if (string.IsNullOrEmpty(path) == true)
            {
                return "";
            }

            return RussianNames.GetTranslation("WeaponBalanceDescriptions", path) ?? "";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotSupportedException();
        }
    }
}
