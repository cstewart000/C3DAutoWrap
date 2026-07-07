using Autodesk.AutoCAD.DatabaseServices;

namespace C3DAutoWrap.Models
{
    internal sealed class WrapSettings
    {
        public double Rise { get; set; }
        public double Run { get; set; }
        public double TransitionLength { get; set; }
        public string CriteriaName { get; set; }
        public ObjectId TargetSurfaceId { get; set; }
        public ObjectId SiteId { get; set; }

        public double SlopeRatio => Run / Rise;
    }
}
