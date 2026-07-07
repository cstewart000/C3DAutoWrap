using System;
using System.IO;
using System.Reflection;
using C3DAutoWrap.Utils;

namespace C3DAutoWrap.Config
{
    internal sealed class PluginConfig
    {
        public double DefaultRise { get; set; } = 1.0;
        public double DefaultRun { get; set; } = 2.0;
        public double MinTransitionDistance { get; set; } = 5.0;
        public double DefaultTransitionLength { get; set; } = 20.0;
        public double WallOffsetDistance { get; set; } = 0.5;
        public double DaylightStepSize { get; set; } = 1.0;
        public double MaxDaylightSearchDistance { get; set; } = 200.0;

        public static PluginConfig Load()
        {
            var cfg = new PluginConfig();
            var path = Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) ?? ".", "C3DAutoWrap.config.json");
            if (!File.Exists(path))
            {
                Logger.Info("Config not found, using defaults.");
                return cfg;
            }

            foreach (var line in File.ReadAllLines(path))
            {
                if (line.Contains("DefaultBatterSlope"))
                    ParseSlope(line, cfg);
                else if (line.Contains("MinTransitionDistance"))
                    cfg.MinTransitionDistance = ReadDouble(line, cfg.MinTransitionDistance);
                else if (line.Contains("DefaultTransitionLength"))
                    cfg.DefaultTransitionLength = ReadDouble(line, cfg.DefaultTransitionLength);
                else if (line.Contains("WallOffsetDistance"))
                    cfg.WallOffsetDistance = ReadDouble(line, cfg.WallOffsetDistance);
                else if (line.Contains("DaylightStepSize"))
                    cfg.DaylightStepSize = ReadDouble(line, cfg.DaylightStepSize);
                else if (line.Contains("MaxDaylightSearchDistance"))
                    cfg.MaxDaylightSearchDistance = ReadDouble(line, cfg.MaxDaylightSearchDistance);
            }

            Logger.Info(string.Format("Config loaded: slope {0}:{1}", cfg.DefaultRise, cfg.DefaultRun));
            return cfg;
        }

        private static void ParseSlope(string line, PluginConfig cfg)
        {
            var start = line.IndexOf('"') + 1;
            var end = line.LastIndexOf('"');
            if (start <= 0 || end <= start) return;
            var parts = line.Substring(start, end - start).Split(':');
            if (parts.Length != 2) return;
            cfg.DefaultRise = double.Parse(parts[0]);
            cfg.DefaultRun = double.Parse(parts[1]);
        }

        private static double ReadDouble(string line, double fallback)
        {
            var idx = line.IndexOf(':');
            if (idx < 0) return fallback;
            var raw = line.Substring(idx + 1).Trim().TrimEnd(',', ' ');
            return double.TryParse(raw, out var val) ? val : fallback;
        }
    }
}
