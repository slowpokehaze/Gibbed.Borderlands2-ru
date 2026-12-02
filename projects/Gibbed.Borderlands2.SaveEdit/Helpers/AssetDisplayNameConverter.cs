/* Display-only converter for asset paths.
 *
 * The combo boxes in weapon/item editors are bound to raw asset paths
 * (e.g. "GD_Weap_Pistol.A_Weapons.WeaponType_Pistol") because these exact
 * strings are stored in save files. This converter only changes how the
 * dropdown list items are displayed, translating them to Russian when a
 * translation exists. The underlying value is never modified.
 */

using System;
using System.Collections.Generic;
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

            russian = RussianNames.GetTranslation("WeaponBalanceNames", path);
            if (russian != null)
            {
                return GetBalanceDisplay(path, russian);
            }

            if (InfoManager.WeaponBalance != null &&
                InfoManager.WeaponBalance.TryGetValue(path, out var balance) == true)
            {
                return GetBalanceDisplay(path, null);
            }

            if (IsWeaponPartPath(path) == true)
            {
                return GetPartDisplay(path);
            }

            if (InfoManager.WeaponTypes.TryGetValue(path, out var weaponType) == true &&
                string.IsNullOrEmpty(weaponType.Name) == false)
            {
                // Weapon types repeat per manufacturer (8x "Пистолет" etc.),
                // so qualify the display name with the manufacturer.
                return GetWeaponTypeDisplay(path, weaponType.Name);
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

        private static readonly HashSet<string> ManufacturerTokens = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "Bandit", "BanditMade", "Dahl", "Hyperion", "Jakobs", "Maliwan", "Malwan", "Tediore", "Tedior",
            "Torgue", "Vladof", "Anshin", "Pangolin", "Gearbox",
        };

        private static readonly Dictionary<string, string> RarityByNumber =
            new Dictionary<string, string>(StringComparer.Ordinal)
            {
                { "0", "обычный" },
                { "1", "обычный" },
                { "2", "необычный" },
                { "3", "редкий" },
                { "4", "эпический" },
                { "5", "легендарный" },
                { "6", "перламутровый" },
            };

        private static readonly Dictionary<string, string> RarityByLabel =
            new Dictionary<string, string>(StringComparer.Ordinal)
            {
                { "Uncommon", "необычный" },
                { "Rare", "редкий" },
                { "VeryRare", "эпический" },
                { "Alien", "Э-тех" },
            };

        private static readonly Dictionary<string, string> TypeNames =
            new Dictionary<string, string>(StringComparer.Ordinal)
            {
                { "Pistol", "Пистолет" },
                { "SMG", "Пистолет-пулемёт" },
                { "SG", "Дробовик" },
                { "AR", "Штурмовая винтовка" },
                { "RL", "Ракетомёт" },
                { "Sniper", "Снайперская винтовка" },
                { "SR", "Снайперская винтовка" },
                { "Weapon", "Оружие" },
            };

        private static readonly Dictionary<string, string> ElementNames =
            new Dictionary<string, string>(StringComparer.Ordinal)
            {
                { "Corrosive", "едкий" },
                { "Fire", "огонь" },
                { "Shock", "шок" },
                { "Slag", "слаг" },
                { "Explosive", "взрыв" },
            };

        private static bool IsDigits(string text)
        {
            if (string.IsNullOrEmpty(text) == true)
            {
                return false;
            }

            foreach (var c in text)
            {
                if (char.IsDigit(c) == false)
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// Builds a readable balance label with the weapon name/type and rarity,
        /// e.g. "Череполом (легендарный)" or "Пистолет (Джейкобс) — эпический [4]".
        /// </summary>
        private static string GetBalanceDisplay(string path, string name)
        {
            var parts = path.Split('.');
            var tail = parts[parts.Length - 1];
            var section = parts.Length >= 3 ? parts[parts.Length - 2] : "";

            var tokens = tail.Split('_');
            string number = null;
            string label = null;
            for (int i = 1; i < tokens.Length; i++)
            {
                if (IsDigits(tokens[i]) == true)
                {
                    number = tokens[i];
                    if (i + 1 < tokens.Length)
                    {
                        label = tokens[i + 1];
                    }

                    break;
                }
            }

            string rarity = null;
            if (section.Contains("Legendary") == true)
            {
                rarity = "легендарный";
            }
            else if (section.Contains("Unique") == true)
            {
                rarity = "уникальный";
            }
            else if (path.Contains("Seraph") == true)
            {
                rarity = "серафимский";
            }
            else if (path.Contains("BossWeapons") == true ||
                     path.Contains("Sage_Weapons") == true ||
                     path.Contains("Aster_Weapons") == true)
            {
                // DLC unique weapons (Pimpernel, Sand Hawk, Elephant Gun, Grog Nozzle, ...)
                rarity = "уникальный";
            }

            if (rarity == null && label != null)
            {
                RarityByLabel.TryGetValue(label, out rarity);
            }

            if (rarity == null && number != null)
            {
                if (string.Equals(label, "Alien", StringComparison.OrdinalIgnoreCase) == true)
                {
                    rarity = "Э-тех";
                }
                else
                {
                    RarityByNumber.TryGetValue(number, out rarity);
                }
            }

            if (rarity == null)
            {
                rarity = "особый";
            }

            if (name != null)
            {
                return $"{name} ({rarity})";
            }

            string typeRu;
            if (TypeNames.TryGetValue(tokens[0], out typeRu) == false)
            {
                typeRu = tokens[0];
            }

            var manufacturerPart = "";
            if (tokens.Length > 1 && ManufacturerTokens.Contains(tokens[1]) == true)
            {
                var manufacturerName =
                    RussianNames.GetTranslation("Manufacturers", "GD_Manufacturers.Manufacturers." + tokens[1]) ??
                    tokens[1];
                manufacturerPart = $" ({manufacturerName})";
            }

            var elementPart = "";
            string elementRu;
            if (label != null && ElementNames.TryGetValue(label, out elementRu) == true)
            {
                elementPart = $", стихия: {elementRu}";
            }

            var numberPart = number != null ? $" [{number}]" : "";
            return $"{typeRu}{manufacturerPart} — {rarity}{numberPart}{elementPart}";
        }

        private static string GetWeaponTypeDisplay(string path, string name)
        {
            var manufacturer = GetManufacturerToken(path);
            if (manufacturer == null)
            {
                return name;
            }

            var manufacturerName =
                RussianNames.GetTranslation("Manufacturers", "GD_Manufacturers.Manufacturers." + manufacturer) ??
                manufacturer;

            // DLC weapon types duplicate main-game ones; mark them.
            if (path.StartsWith("GD_Anemone", StringComparison.OrdinalIgnoreCase) == true)
            {
                return $"{name} ({manufacturerName}, DLC)";
            }

            return $"{name} ({manufacturerName})";
        }

        private static readonly Dictionary<string, string> PartSlotNames =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                { "Body", "Корпус" },
                { "Barrel", "Ствол" },
                { "Grip", "Рукоять" },
                { "Sight", "Прицел" },
                { "Stock", "Приклад" },
                { "Accessory", "Аксессуар" },
                { "Battery", "Батарея" },
                { "Capacitor", "Конденсатор" },
                { "Payload", "Заряд" },
                { "Delivery", "Доставка" },
                { "Fuse", "Фитиль" },
                { "Sphere", "Радиус" },
                { "Damage", "Урон" },
                { "DamageRadius", "Радиус урона" },
                { "ChildCount", "Дочерние гранаты" },
                { "StatusDamage", "Урон эффектов" },
                { "Trigger", "Запал" },
                { "Elemental", "Элемент" },
                { "Material", "Материал" },
            };

        // ordered: more specific patterns first
        private static readonly List<KeyValuePair<string, string>> AccessoryNames =
            new List<KeyValuePair<string, string>>
            {
                new KeyValuePair<string, string>("CrackedSash", "Перевязь"),
                new KeyValuePair<string, string>("LoveThumper", "Влюблённый толкатель"),
                new KeyValuePair<string, string>("Roid_Order", "Порядок"),
                new KeyValuePair<string, string>("1340", "Щит 1340"),
                new KeyValuePair<string, string>("ThresherRaid", "Стероидный (рейд)"),
                new KeyValuePair<string, string>("Singularity", "Чёрная дыра"),
                new KeyValuePair<string, string>("DeadlyBloom", "Смертельный первоцвет"),
                new KeyValuePair<string, string>("Phoenix", "Огненный ястреб"),
                new KeyValuePair<string, string>("PotOGold", "Горшочек с золотом"),
                new KeyValuePair<string, string>("Aequitas", "Aequitas"),
                new KeyValuePair<string, string>("Simulant", "Симулянт"),
                new KeyValuePair<string, string>("Transformer", "Трансформер"),
                new KeyValuePair<string, string>("Absorption", "Поглощение"),
                new KeyValuePair<string, string>("Juggernaut", "Джаггернаут"),
                new KeyValuePair<string, string>("Chimera", "Химера"),
                new KeyValuePair<string, string>("Booster", "Бустер"),
                new KeyValuePair<string, string>("Impact", "Импакт"),
                new KeyValuePair<string, string>("Spike", "Шипы"),
                new KeyValuePair<string, string>("Roid", "Стероидный"),
                new KeyValuePair<string, string>("Nova", "Волна"),
                new KeyValuePair<string, string>("MoonClip", "Лунная обойма"),
                new KeyValuePair<string, string>("ShotgunShell", "Картечь"),
                new KeyValuePair<string, string>("VerticalGrip", "Вертикальная рукоять"),
                new KeyValuePair<string, string>("StockCover", "Накладка приклада"),
                new KeyValuePair<string, string>("StockTube", "Труба приклада"),
                new KeyValuePair<string, string>("TipCover", "Наконечник"),
                new KeyValuePair<string, string>("BulletSpeed", "скорость пули"),
                new KeyValuePair<string, string>("RocketSpeed", "скорость ракеты"),
                new KeyValuePair<string, string>("SwapSpeed", "смена оружия"),
                new KeyValuePair<string, string>("Bayonet", "Штык"),
                new KeyValuePair<string, string>("MagSize", "Магазин"),
                new KeyValuePair<string, string>("Mag", "Магазин"),
                new KeyValuePair<string, string>("FireRate", "Скорострельность"),
                new KeyValuePair<string, string>("Firerate", "Скорострельность"),
                new KeyValuePair<string, string>("Accelerated", "Ускорение"),
                new KeyValuePair<string, string>("Damage", "Урон"),
                new KeyValuePair<string, string>("Critical", "Крит"),
                new KeyValuePair<string, string>("Accuracy", "Точность"),
                new KeyValuePair<string, string>("Accurate", "Точность"),
                new KeyValuePair<string, string>("Acc", "Точность"),
                new KeyValuePair<string, string>("Stability", "Стабилизатор"),
                new KeyValuePair<string, string>("Stabilized", "Стабилизатор"),
                new KeyValuePair<string, string>("Wild", "Разброс"),
                new KeyValuePair<string, string>("Reload", "Перезарядка"),
                new KeyValuePair<string, string>("Double", "Двойной выстрел"),
                new KeyValuePair<string, string>("Bipod", "Сошка"),
                new KeyValuePair<string, string>("Foregrip", "Цевьё"),
                new KeyValuePair<string, string>("Grip", "Цевьё"),
                new KeyValuePair<string, string>("Mount", "Крепление"),
                new KeyValuePair<string, string>("Shroud", "Кожух"),
                new KeyValuePair<string, string>("Clamp", "Зажим"),
                new KeyValuePair<string, string>("Box", "Короб"),
                new KeyValuePair<string, string>("BodyMod", "Модификация"),
                new KeyValuePair<string, string>("Gripper", "Держатель"),
                new KeyValuePair<string, string>("Handle", "Рукоятка"),
                new KeyValuePair<string, string>("Laser", "Лазер"),
                new KeyValuePair<string, string>("Tech", "Тех."),
                new KeyValuePair<string, string>("Stock", "Приклад"),
                new KeyValuePair<string, string>("Body", "Корпус"),
            };

        private static bool IsWeaponPartPath(string path)
        {
            if (path == null)
            {
                return false;
            }

            var parts = path.Split('.');
            if (parts.Length < 3)
            {
                return false;
            }

            return PartSlotNames.ContainsKey(parts[1]) == true;
        }

        /// <summary>
        /// Builds a readable part label, e.g. "Ствол (Джейкобс)" or "Материал (Маливан) [3]".
        /// Public so PartDescriptionConverter can do reverse lookups from display names.
        /// </summary>
        public static string GetPartDisplay(string path)
        {
            var parts = path.Split('.');
            var slot = parts[1];
            var tail = parts[parts.Length - 1];

            if (tail.IndexOf("None", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return "Нет";
            }

            var slotName = PartSlotNames[slot];

            if (slot == "Elemental")
            {
                foreach (var pair in ElementNames)
                {
                    if (tail.IndexOf(pair.Key, StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        return $"Элемент ({pair.Value})";
                    }
                }

                return "Элемент";
            }

            string manufacturer = null;
            foreach (var token in tail.Split('_'))
            {
                if (ManufacturerTokens.Contains(token) == true)
                {
                    manufacturer = token;
                    break;
                }
            }

            string manufacturerPart = "";
            if (manufacturer != null)
            {
                var manufacturerName =
                    RussianNames.GetTranslation("Manufacturers", "GD_Manufacturers.Manufacturers." + manufacturer) ??
                    manufacturer;
                manufacturerPart = $" ({manufacturerName})";
            }

            if (slot == "Delivery" || slot == "Payload")
            {
                if (IsGrenadePath(path) == true)
                {
                    foreach (var pair in GrenadePartNames)
                    {
                        if (tail.IndexOf(pair.Key, StringComparison.OrdinalIgnoreCase) >= 0)
                        {
                            return $"{slotName} ({pair.Value})";
                        }
                    }
                }

                return slotName;
            }

            if (slot == "DamageRadius" && IsGrenadePath(path) == true)
            {
                foreach (var pair in GrenadeRadiusNames)
                {
                    if (tail.IndexOf(pair.Key, StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        return $"{slotName} ({pair.Value})";
                    }
                }

                return slotName;
            }

            // grenade stat parts come in levels: Damage_Grade0..7, Trigger_Grade3, ...
            if (slot != "Accessory" && IsGrenadePath(path) == true)
            {
                var gradeMatch = System.Text.RegularExpressions.Regex.Match(tail, @"Grade(\d+)", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
                if (gradeMatch.Success == true)
                {
                    return $"{slotName} [{gradeMatch.Groups[1].Value}]";
                }
            }

            if (slot == "Accessory")
            {
                // grenade accessory = elemental damage bonus in grades
                if (IsGrenadePath(path) == true)
                {
                    string elementRu2 = null;
                    foreach (var pair in ElementNames)
                    {
                        if (tail.IndexOf(pair.Key, StringComparison.OrdinalIgnoreCase) >= 0)
                        {
                            elementRu2 = pair.Value;
                            break;
                        }
                    }

                    var grenadeGrade = System.Text.RegularExpressions.Regex.Match(tail, @"Grade(\d+)", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
                    var level = grenadeGrade.Success == true ? $" [{grenadeGrade.Groups[1].Value}]" : "";
                    if (elementRu2 != null)
                    {
                        return $"Стихийный бонус ({elementRu2}){level}";
                    }

                    return $"Аксессуар{level}";
                }

                string accessoryName = null;
                foreach (var pair in AccessoryNames)
                {
                    if (tail.IndexOf(pair.Key, StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        accessoryName = pair.Value;
                        break;
                    }
                }

                if (accessoryName == null)
                {
                    accessoryName = "Аксессуар";
                }

                // tier suffix for weapon accessories (Bayonet_1, Tech_3_Firerate);
                // shield accessory numbers are effect tiers, not worth showing
                var numberMatch = System.Text.RegularExpressions.Regex.Match(tail, @"_(\d+)");
                var isShieldAccessory = path.Contains("Shields") == true;
                if (numberMatch.Success == true &&
                    (isShieldAccessory == false ||
                     tail.IndexOf("Bayonet", StringComparison.OrdinalIgnoreCase) >= 0))
                {
                    accessoryName += $" [{numberMatch.Groups[1].Value}]";
                }

                var slotLabel = path.Contains("Shields") == true ? "Спецспособность" : "Аксессуар";
                return $"{slotLabel} ({accessoryName})";
            }

            if (slot == "Material")
            {
                var number = "";
                var underscore = tail.LastIndexOf('_');
                if (underscore >= 0 && underscore + 1 < tail.Length)
                {
                    var suffix = tail.Substring(underscore + 1);
                    if (suffix.Length > 0 && suffix.Length <= 2 &&
                        IsDigits(suffix) == true)
                    {
                        number = $" [{suffix}]";
                    }
                }

                return $"Материал{manufacturerPart}{number}";
            }

            return $"{slotName}{manufacturerPart}";
        }

        // ordered: more specific patterns first — grenade delivery/payload tails
        private static readonly List<KeyValuePair<string, string>> GrenadePartNames =
            new List<KeyValuePair<string, string>>
            {
                // delivery
                new KeyValuePair<string, string>("Homing_Sticky", "самонаводящаяся, липкая"),
                new KeyValuePair<string, string>("Homing", "самонаводящаяся"),
                new KeyValuePair<string, string>("Lob_Flamer", "навесная, огнемёт"),
                new KeyValuePair<string, string>("Lob_Sticky", "навесная, липкая"),
                new KeyValuePair<string, string>("Lob", "навесная"),
                new KeyValuePair<string, string>("LongBow_Sticky", "Лонгбоу, липкая"),
                new KeyValuePair<string, string>("LongBow", "Лонгбоу (дальний бросок)"),
                new KeyValuePair<string, string>("Fastball", "Фастбол"),
                new KeyValuePair<string, string>("NastySurprise", "Мерзкий сюрприз"),
                new KeyValuePair<string, string>("RollingThunder", "Гремящий гром"),
                new KeyValuePair<string, string>("Rubberized", "резиновая"),
                new KeyValuePair<string, string>("SkyRocket", "фейерверк"),
                new KeyValuePair<string, string>("ChainLightning", "цепная молния"),
                new KeyValuePair<string, string>("LightningBolt", "грозовая стрелa"),
                new KeyValuePair<string, string>("FireStorm", "огненный шторм"),
                new KeyValuePair<string, string>("Fireball", "огненный шар"),
                new KeyValuePair<string, string>("MagicMissileRare", "магическая ракета (редкая)"),
                new KeyValuePair<string, string>("MagicMissile", "магическая ракета"),
                new KeyValuePair<string, string>("Blade", "клинок"),
                // payload
                new KeyValuePair<string, string>("BonusPackage", "Бонус-пакет"),
                new KeyValuePair<string, string>("BouncingBetty", "Прыгающая Бетти"),
                new KeyValuePair<string, string>("BouncingBonny", "Прыгающая Бонни"),
                new KeyValuePair<string, string>("FlameSpurt", "Огненный фонтан"),
                new KeyValuePair<string, string>("FusterCluck", "Каша-малаша"),
                new KeyValuePair<string, string>("KissOfDeath", "Поцелуй смерти"),
                new KeyValuePair<string, string>("Exterminator", "Истребитель"),
                new KeyValuePair<string, string>("Singularity", "Чёрная дыра"),
                new KeyValuePair<string, string>("Quasar", "Квазар"),
                new KeyValuePair<string, string>("Transfusion", "Трансфузия"),
                new KeyValuePair<string, string>("AreaEffect", "область действия"),
                new KeyValuePair<string, string>("Standard", "стандартный"),
                new KeyValuePair<string, string>("Mirv", "МИРВ"),
                new KeyValuePair<string, string>("Leech", "Пиявка"),
            };

        private static readonly Dictionary<string, string> GrenadeRadiusNames =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                { "ExtraLarge", "очень большой" },
                { "Large", "большой" },
                { "Normal", "обычный" },
                { "Small", "малый" },
            };

        private static bool IsGrenadePath(string path)
        {
            return path.IndexOf("GrenadeMods", StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private static string GetManufacturerToken(string path)
        {
            var separator = path.LastIndexOf('.');
            if (separator < 0)
            {
                return null;
            }

            var tail = path.Substring(separator + 1);
            var underscore = tail.IndexOf('_');
            if (underscore < 0)
            {
                return null;
            }

            var rest = tail.Substring(underscore + 1);
            var tokens = rest.Split('_');

            // "WT_SMG_Hyperion" has the manufacturer in the second token.
            var index = string.Equals(tokens[0], "SMG", StringComparison.OrdinalIgnoreCase) == true ? 1 : 0;
            if (index >= tokens.Length)
            {
                return null;
            }

            return ManufacturerTokens.Contains(tokens[index]) == true ? tokens[index] : null;
        }
    }
}
