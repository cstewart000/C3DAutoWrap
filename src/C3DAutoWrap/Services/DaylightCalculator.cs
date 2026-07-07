using System;
using Autodesk.AutoCAD.Geometry;
using Autodesk.Civil.DatabaseServices;
using C3DAutoWrap.Config;
using C3DAutoWrap.Models;
using C3DAutoWrap.Utils;

namespace C3DAutoWrap.Services
{
    internal static class DaylightCalculator
    {
        public static bool TryFindDaylight(
            TinSurface surface, Point3d start, Vector3d outward, WrapSettings settings,
            PluginConfig cfg, out Point3d daylight)
        {
            daylight = start;
            var horiz = outward.GetNormal();
            var step = cfg.DaylightStepSize;
            var maxDist = Math.Max(settings.TransitionLength * 3.0, cfg.MaxDaylightSearchDistance);
            var zStart = start.Z;
            var runPerUnit = settings.Run / settings.Rise;
            var isFill = IsFillScenario(surface, start);

            for (var d = step; d <= maxDist; d += step)
            {
                var xy = start + (horiz * d);
                double surfZ;
                try { surfZ = surface.FindElevationAtXY(xy.X, xy.Y); }
                catch { continue; }

                var gradeZ = isFill ? zStart + (d / runPerUnit) : zStart - (d / runPerUnit);
                if (Crossed(isFill, gradeZ, surfZ, step))
                {
                    daylight = new Point3d(xy.X, xy.Y, surfZ);
                    Logger.Info(string.Format("Daylight ({0}) at {1:F1}m, Z={2:F2}",
                        isFill ? "fill" : "cut", d, surfZ));
                    return true;
                }
            }

            Logger.Error("Could not find daylight within search distance.");
            return false;
        }

        private static bool IsFillScenario(TinSurface surface, Point3d start)
        {
            try
            {
                var surfZ = surface.FindElevationAtXY(start.X, start.Y);
                return start.Z < surfZ;
            }
            catch { return false; }
        }

        private static bool Crossed(bool isFill, double gradeZ, double surfZ, double step)
        {
            return Math.Abs(gradeZ - surfZ) < step * 0.5 || (isFill ? gradeZ >= surfZ : gradeZ <= surfZ);
        }
    }
}
