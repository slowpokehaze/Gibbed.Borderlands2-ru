/* Display-only converter for asset paths.
 *
 * The combo boxes in weapon/item editors are bound to raw asset paths
 * (e.g. "GD_Weap_Pistol.A_Weapons.WeaponType_Pistol") because these exact
 * strings are stored in save files. This converter only changes how the
 * dropdown list items are displayed, translating them to Russian when a
 * translation exists. The underlying value is never modified.
 */

using System;
using System.Globalization;
using System.Windows.Data;
using Gibbed.Borderlands2.GameInfo;

namespace Gibbed.Borderlands2.SaveEdit.Helpers
{
    public class AssetDisplayNameConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var path = value as string;
            if (string.IsNullOrEmpty(path) == true)
            {
                return value ?? "";
            }

            string russian;

            russian = RussianNames.GetTranslation("Manufacturers", path);
            if (russian != null)
            {
                return russian;
            }

            if (InfoManager.WeaponTypes.TryGetValue(path, out var weaponType) == true &&
                string.IsNullOrEmpty(weaponType.Name) == false)
            {
                return weaponType.Name;
            }

            if (InfoManager.WeaponNameParts.TryGetValue(path, out var weaponNamePart) == true &&
                string.IsNullOrEmpty(weaponNamePart.Name) == false)
            {
                return weaponNamePart.Name;
            }

            if (InfoManager.ItemNameParts.TryGetValue(path, out var itemNamePart) == true &&
                string.IsNullOrEmpty(itemNamePart.Name) == false)
            {
                return itemNamePart.Name;
            }

            if (InfoManager.Customizations.TryGetValue(path, out var customization) == true &&
                string.IsNullOrEmpty(customization.Name) == false)
            {
                return customization.Name;
            }

            return path;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotSupportedException();
        }
    }
}
