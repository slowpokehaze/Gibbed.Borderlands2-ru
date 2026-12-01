/* Russian localization overlay for game data dumps.
 *
 * Loads "Russian Names.json" and replaces human-readable display names
 * (Name / StationDisplayName) in InfoManager collections. Internal asset
 * keys (ResourcePath) are never modified, so save files remain valid.
 *
 * Mappings are value-based first (English display name -> Russian), then
 * key-based (asset path -> Russian). Missing entries fall back to English.
 */

using System;
using System.Collections.Generic;

namespace Gibbed.Borderlands2.GameInfo
{
    public static class RussianNames
    {
        private const string ResourceName = "Russian Names";

        private static Dictionary<string, Dictionary<string, string>> _Data;
        private static readonly Dictionary<string, Dictionary<string, string>> _LookupCache =
            new Dictionary<string, Dictionary<string, string>>();

        /// <summary>
        /// Case-insensitive lookup of a translation for display purposes.
        /// Returns null when no translation exists.
        /// </summary>
        public static string GetTranslation(string section, string key)
        {
            if (key == null)
            {
                return null;
            }

            var data = GetData();
            if (data.TryGetValue(section, out var map) == false || map == null || map.Count == 0)
            {
                return null;
            }

            if (_LookupCache.TryGetValue(section, out var cache) == false)
            {
                cache = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                foreach (var kv in map)
                {
                    if (cache.ContainsKey(kv.Key) == false)
                    {
                        cache.Add(kv.Key, kv.Value);
                    }
                }

                _LookupCache[section] = cache;
            }

            return cache.TryGetValue(key, out var translation) == true ? translation : null;
        }

        /// <summary>
        /// Returns the raw key/value pairs of a section, or null when it does not exist.
        /// Used for reverse lookups (display name -> asset path).
        /// </summary>
        public static IEnumerable<KeyValuePair<string, string>> GetSection(string section)
        {
            var data = GetData();
            if (data.TryGetValue(section, out var map) == false || map == null)
            {
                return null;
            }

            return map;
        }

        public static void Apply()
        {
            var data = GetData();
            if (data == null)
            {
                return;
            }

            ApplyTo(data, "WeaponTypes", () => InfoManager.WeaponTypes, d => d.Name, (d, v) => d.Name = v);
            ApplyTo(data, "WeaponNameParts", () => InfoManager.WeaponNameParts, d => d.Name, (d, v) => d.Name = v);
            ApplyTo(data, "ItemNameParts", () => InfoManager.ItemNameParts, d => d.Name, (d, v) => d.Name = v);
            ApplyTo(data, "Customizations", () => InfoManager.Customizations, d => d.Name, (d, v) => d.Name = v);
            ApplyTo(data, "DownloadableContents", () => InfoManager.DownloadableContents, d => d.Name, (d, v) => d.Name = v);
            ApplyTo(data, "DownloadablePackages", () => InfoManager.DownloadablePackages, d => d.DisplayName, (d, v) => d.DisplayName = v);
            ApplyTo(data, "PlayerClasses", () => InfoManager.PlayerClasses, d => d.Name, (d, v) => d.Name = v);
            ApplyTo(data, "TravelStations", () => InfoManager.TravelStations, d => d.StationDisplayName, (d, v) => d.StationDisplayName = v);
        }

        private static void ApplyTo<TDefinition>(
            Dictionary<string, Dictionary<string, string>> data,
            string section,
            Func<InfoDictionary<TDefinition>> getItems,
            Func<TDefinition, string> getName,
            Action<TDefinition, string> setName)
            where TDefinition : class
        {
            if (data.TryGetValue(section, out var map) == false || map == null || map.Count == 0)
            {
                return;
            }

            foreach (var kv in getItems().Items)
            {
                var definition = kv.Value;
                if (definition == null)
                {
                    continue;
                }

                var current = getName(definition);
                if (string.IsNullOrEmpty(current) == true)
                {
                    continue;
                }

                // value-based (English display name -> Russian)
                if (map.TryGetValue(current, out var russian) == true)
                {
                    setName(definition, russian);
                    continue;
                }

                // key-based (asset path -> Russian)
                if (map.TryGetValue(kv.Key, out russian) == true)
                {
                    setName(definition, russian);
                }
            }
        }

        private static Dictionary<string, Dictionary<string, string>> GetData()
        {
            if (_Data != null)
            {
                return _Data;
            }

            try
            {
                _Data = Loaders.LoaderHelper.Deserialize<Dictionary<string, Dictionary<string, string>>>(ResourceName);
            }
            catch
            {
                // Localization must never break the editor.
                _Data = new Dictionary<string, Dictionary<string, string>>();
            }

            return _Data;
        }
    }
}
