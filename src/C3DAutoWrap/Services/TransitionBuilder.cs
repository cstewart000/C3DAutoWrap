using System;
using System.Collections.Generic;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Geometry;
using Autodesk.Civil.DatabaseServices;
using C3DAutoWrap.Config;
using C3DAutoWrap.Models;
using C3DAutoWrap.Utils;

namespace C3DAutoWrap.Services
{
    internal static class TransitionBuilder
    {
        public static List<ObjectId> Build(
            Transaction tr, Database db, ObjectId wallId, ObjectId gradingId,
            WrapSettings settings, PluginConfig cfg)
        {
            var created = new List<ObjectId>();
            var wall = (FeatureLine)tr.GetObject(wallId, OpenMode.ForRead);
            var grading = (FeatureLine)tr.GetObject(gradingId, OpenMode.ForRead);
            if (!GeometryHelper.TryGetEndpoints(wall, out var wStart, out var wEnd))
                throw new InvalidOperationException("Wall feature line needs at least 2 points.");
            if (!GeometryHelper.TryGetEndpoints(grading, out var gStart, out var gEnd))
                throw new InvalidOperationException("Grading feature line needs at least 2 points.");

            var wallDir = GeometryHelper.HorizontalDirection(wStart, wEnd);
            var outward = PickOutward(wStart, wEnd, gStart, gEnd, wallDir);
            CreateEndWrap(tr, db, created, wStart, wallDir, outward, settings, cfg, "Start");
            CreateEndWrap(tr, db, created, wEnd, wallDir.Negate(), outward, settings, cfg, "End");
            Logger.Info(string.Format("Built {0} transition feature lines.", created.Count));
            return created;
        }

        private static Vector3d PickOutward(
            Point3d wStart, Point3d wEnd, Point3d gStart, Point3d gEnd, Vector3d wallDir)
        {
            var wMid = wStart + ((wEnd - wStart) * 0.5);
            var gMid = gStart + ((gEnd - gStart) * 0.5);
            var toGrade = GeometryHelper.HorizontalDirection(wMid, gMid);
            var left = GeometryHelper.PerpendicularLeft(wallDir);
            return left.DotProduct(toGrade) >= 0 ? left : left.Negate();
        }

        private static void CreateEndWrap(
            Transaction tr, Database db, List<ObjectId> created,
            Point3d wallEnd, Vector3d alongWall, Vector3d outwardBase,
            WrapSettings settings, PluginConfig cfg, string label)
        {
            var sign = alongWall.DotProduct(outwardBase) >= 0 ? 1.0 : -1.0;
            var outward = outwardBase * sign;
            var toe = GeometryHelper.OffsetPoint(wallEnd, outward, cfg.WallOffsetDistance);
            var tip = GeometryHelper.OffsetPoint(toe, outward, settings.TransitionLength);
            var surface = (TinSurface)tr.GetObject(settings.TargetSurfaceId, OpenMode.ForRead);

            if (!DaylightCalculator.TryFindDaylight(surface, toe, outward, settings, cfg, out var daylight))
                daylight = tip;

            var pts = new Point3dCollection { toe, tip, daylight };
            var plId = GeometryHelper.CreatePolyline3d(tr, db, pts);
            var flId = settings.SiteId.IsNull
                ? FeatureLine.Create("ABW_Trans_" + label, plId)
                : FeatureLine.Create("ABW_Trans_" + label, plId, settings.SiteId);
            ((Entity)tr.GetObject(plId, OpenMode.ForWrite)).Erase();
            created.Add(flId);
            Logger.Info("Transition FL created: " + label);
        }
    }
}
