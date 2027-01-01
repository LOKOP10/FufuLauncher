/*
Copyright (c) FufuLauncher Dev Team. All rights reserved.
Licensed under the MIT License.
*/

using System.Text.Json;

namespace FufuLauncher.Views
{
    public class BrowserConfig
    {
        private const string DefaultHomePage = "about:blank";
        private const string BlockedEndpointPrefix = "http://127.0.0.1:9/blocked";

        public string HomePage
        {
            get;
            set;
        } = DefaultHomePage;

        public double ZoomFactor
        {
            get;
            set;
        } = 1.0;

        public string FastForwardKey
        {
            get;
            set;
        } = "ArrowRight";

        public string RewindKey
        {
            get;
            set;
        } = "ArrowLeft";

        public bool EnableHighPriority
        {
            get;
            set;
        }

        [System.Text.Json.Serialization.JsonIgnore]
        public static string ConfigPath => Path.Combine(Helpers.AppPaths.DataDir, "browser_config.json");

        public static BrowserConfig Load()
        {
            try
            {
                if (File.Exists(ConfigPath))
                {
                    var json = File.ReadAllText(ConfigPath);
                    var config = JsonSerializer.Deserialize<BrowserConfig>(json) ?? new BrowserConfig();
                    if (string.IsNullOrWhiteSpace(config.HomePage) ||
                        config.HomePage.StartsWith(BlockedEndpointPrefix, StringComparison.OrdinalIgnoreCase))
                    {
                        config.HomePage = DefaultHomePage;
                    }

                    return config;
                }
            }
            catch
            {
            }

            return new BrowserConfig();
        }

        public void Save()
        {
            try
            {
                var options = new JsonSerializerOptions { WriteIndented = true };
                var json = JsonSerializer.Serialize(this, options);
                File.WriteAllText(ConfigPath, json);
            }
            catch
            {
            }
        }
    }
}