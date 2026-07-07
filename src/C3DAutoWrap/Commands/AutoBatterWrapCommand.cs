using System;
using System.Collections.Generic;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Runtime;
using C3DAutoWrap.Models;
using C3DAutoWrap.Services;
using C3DAutoWrap.Utils;

namespace C3DAutoWrap.Commands
{
    public sealed class AutoBatterWrapCommand
    {
        [CommandMethod("AUTOBATTERWRAP", CommandFlags.Modal)]
        public static void Run()
        {
            var doc = Application.DocumentManager.MdiActiveDocument;
            if (doc == null) return;

            var ed = doc.Editor;
            var db = doc.Database;
            var cfg = Plugin.Config;
            var input = new SelectionInput();
            var created = new List<ObjectId>();
            var gradingCount = 0;

            try
            {
                using (doc.LockDocument())
                using (var tr = db.TransactionManager.StartTransaction())
                {
                    if (!SelectionService.TryCollect(ed, tr, input))
                    {
                        tr.Abort();
                        return;
                    }

                    if (!ValidationService.Validate(ed, tr, input))
                    {
                        tr.Abort();
                        return;
                    }

                    if (!PromptService.TryGetSettings(ed, cfg, input, out var settings))
                    {
                        tr.Abort();
                        return;
                    }

                    foreach (var wallId in input.WallFeatureLines)
                    {
                        foreach (var gradingId in input.GradingFeatureLines)
                        {
                            created.AddRange(TransitionBuilder.Build(
                                tr, db, wallId, gradingId, settings, cfg));
                        }
                    }

                    gradingCount = GradingBuilder.ApplyGradings(doc, tr, created, settings);
                    tr.Commit();
                }

                ed.WriteMessage("\nAutoBatter Wrap complete. Created {0} transition line(s), {1} grading(s).",
                    created.Count, gradingCount);
                Logger.Info(string.Format("Done: {0} transitions, {1} gradings.", created.Count, gradingCount));
            }
            catch (Exception ex)
            {
                Logger.Error(ex.Message);
                ed.WriteMessage("\nAutoBatter Wrap failed: {0}", ex.Message);
            }
        }
    }
}
