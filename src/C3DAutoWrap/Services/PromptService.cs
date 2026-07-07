using System;
using Autodesk.AutoCAD.EditorInput;
using C3DAutoWrap.Config;
using C3DAutoWrap.Models;

namespace C3DAutoWrap.Services
{
    internal static class PromptService
    {
        public static bool TryGetSettings(Editor ed, PluginConfig cfg, SelectionInput input, out WrapSettings settings)
        {
            settings = new WrapSettings
            {
                Rise = cfg.DefaultRise,
                Run = cfg.DefaultRun,
                TransitionLength = cfg.DefaultTransitionLength,
                TargetSurfaceId = input.TargetSurfaceId,
                SiteId = input.SiteId
            };

            var slopeOpts = new PromptStringOptions(
                string.Format("\nBatter slope rise:run <{0}:{1}>: ", cfg.DefaultRise, cfg.DefaultRun))
            {
                DefaultValue = cfg.DefaultRise + ":" + cfg.DefaultRun,
                UseDefaultValue = true
            };
            var slopeRes = ed.GetString(slopeOpts);
            if (slopeRes.Status == PromptStatus.OK && !string.IsNullOrWhiteSpace(slopeRes.StringResult))
            {
                var parts = slopeRes.StringResult.Split(':');
                if (parts.Length == 2)
                {
                    settings.Rise = double.Parse(parts[0]);
                    settings.Run = double.Parse(parts[1]);
                }
            }

            var lenOpts = new PromptDoubleOptions(
                string.Format("\nTransition length <{0}>: ", cfg.DefaultTransitionLength))
            {
                DefaultValue = cfg.DefaultTransitionLength,
                UseDefaultValue = true,
                AllowNegative = false,
                AllowZero = false
            };
            var lenRes = ed.GetDouble(lenOpts);
            if (lenRes.Status == PromptStatus.OK)
                settings.TransitionLength = Math.Max(lenRes.Value, cfg.MinTransitionDistance);

            var critRes = ed.GetString("\nGrading criteria name (blank = default): ");
            settings.CriteriaName = critRes.Status == PromptStatus.OK ? critRes.StringResult : string.Empty;
            return true;
        }
    }
}
