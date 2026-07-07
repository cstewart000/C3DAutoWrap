using System;
using System.Collections.Generic;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Geometry;
using Autodesk.Civil.DatabaseServices;
using C3DAutoWrap.Models;
using C3DAutoWrap.Utils;

namespace C3DAutoWrap.Services
{
    internal static class SelectionService
    {
        public static bool TryCollect(Editor ed, Transaction tr, SelectionInput input)
        {
            if (!PickFeatureLines(ed, tr, "\nSelect retaining wall feature line(s): ", input.WallFeatureLines))
                return false;
            if (!PickFeatureLines(ed, tr, "\nSelect grading feature line(s): ", input.GradingFeatureLines))
                return false;
            if (!PickSurface(ed, tr, input))
                return false;

            input.SiteId = ResolveSiteId(tr, input.WallFeatureLines[0]);
            Logger.Info(string.Format("Selected {0} wall FL(s), {1} grading FL(s).",
                input.WallFeatureLines.Count, input.GradingFeatureLines.Count));
            return true;
        }

        private static bool PickFeatureLines(Editor ed, Transaction tr, string msg, List<ObjectId> ids)
        {
            var filter = new SelectionFilter(new[] { new TypedValue(0, "AECC_FEATURE_LINE") });
            var opts = new PromptSelectionOptions { MessageForAdding = msg };
            var res = ed.GetSelection(opts, filter);
            if (res.Status != PromptStatus.OK) return false;

            foreach (var obj in res.Value)
            {
                var fl = tr.GetObject(obj.ObjectId, OpenMode.ForRead) as FeatureLine;
                if (fl != null) ids.Add(obj.ObjectId);
            }

            if (ids.Count == 0)
            {
                Logger.Error("No valid feature lines selected.");
                return false;
            }
            return true;
        }

        private static bool PickSurface(Editor ed, Transaction tr, SelectionInput input)
        {
            var opts = new PromptEntityOptions("\nSelect target surface: ");
            opts.SetRejectMessage("\nMust be a TIN surface.");
            opts.AddAllowedClass(typeof(TinSurface), true);
            var res = ed.GetEntity(opts);
            if (res.Status != PromptStatus.OK) return false;
            input.TargetSurfaceId = res.ObjectId;
            var surf = tr.GetObject(res.ObjectId, OpenMode.ForRead) as TinSurface;
            Logger.Info("Target surface: " + (surf?.Name ?? "unknown"));
            return true;
        }

        private static ObjectId ResolveSiteId(Transaction tr, ObjectId featureLineId)
        {
            var fl = tr.GetObject(featureLineId, OpenMode.ForRead) as FeatureLine;
            return fl?.SiteId ?? ObjectId.Null;
        }
    }
}
