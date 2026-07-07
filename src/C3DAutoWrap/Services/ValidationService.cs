using System;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.Civil.ApplicationServices;
using Autodesk.Civil.DatabaseServices;
using C3DAutoWrap.Models;
using C3DAutoWrap.Utils;

namespace C3DAutoWrap.Services
{
    internal static class ValidationService
    {
        public static bool Validate(Editor ed, Transaction tr, SelectionInput input)
        {
            foreach (var id in input.WallFeatureLines)
            {
                if (!(tr.GetObject(id, OpenMode.ForRead) is FeatureLine))
                {
                    Logger.Error("Wall selection must be feature lines.");
                    return false;
                }
            }

            foreach (var id in input.GradingFeatureLines)
            {
                if (!(tr.GetObject(id, OpenMode.ForRead) is FeatureLine))
                {
                    Logger.Error("Grading selection must be feature lines.");
                    return false;
                }
            }

            if (!(tr.GetObject(input.TargetSurfaceId, OpenMode.ForRead) is TinSurface))
            {
                Logger.Error("Target must be a TIN surface.");
                return false;
            }

            var civilDoc = CivilApplication.ActiveDocument;
            if (civilDoc == null)
            {
                Logger.Error("No active Civil 3D document.");
                return false;
            }

            Logger.Info("Selection validation passed.");
            return true;
        }
    }
}
