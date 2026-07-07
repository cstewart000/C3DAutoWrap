using System;
using System.Collections.Generic;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.Civil.DatabaseServices;
using C3DAutoWrap.Models;
using C3DAutoWrap.Utils;

namespace C3DAutoWrap.Services
{
    internal static class GradingBuilder
    {
        public static int ApplyGradings(
            Document doc, Transaction tr, List<ObjectId> transitionLines, WrapSettings settings)
        {
            var count = 0;
            var ed = doc.Editor;

            foreach (var flId in transitionLines)
            {
                LogGradingIntent(tr, flId, settings);
                ed.SetImpliedSelection(new[] { flId });
                doc.SendStringToExecute("._CreateGrading ", true, false, false);
                Logger.Info("Queued CreateGrading for " + flId.Handle);
                count++;
            }

            PromptSurfaceRebuild(ed, settings.TargetSurfaceId, tr);
            return count;
        }

        private static void LogGradingIntent(Transaction tr, ObjectId flId, WrapSettings settings)
        {
            var fl = (FeatureLine)tr.GetObject(flId, OpenMode.ForRead);
            var surface = (TinSurface)tr.GetObject(settings.TargetSurfaceId, OpenMode.ForRead);
            Logger.Info(string.Format("Grading '{0}' -> '{1}' at {2}:{3}",
                fl.Name, surface.Name, settings.Rise, settings.Run));
        }

        private static void PromptSurfaceRebuild(
            Autodesk.AutoCAD.EditorInput.Editor ed, ObjectId surfaceId, Transaction tr)
        {
            try
            {
                var surf = tr.GetObject(surfaceId, OpenMode.ForRead) as TinSurface;
                Logger.Info("Rebuild surface manually if needed: " + (surf?.Name ?? surfaceId.ToString()));
            }
            catch (Exception ex)
            {
                Logger.Error("Surface check failed: " + ex.Message);
            }
        }
    }
}
