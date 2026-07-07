using System.Collections.Generic;
using Autodesk.AutoCAD.DatabaseServices;

namespace C3DAutoWrap.Models
{
    internal sealed class SelectionInput
    {
        public List<ObjectId> WallFeatureLines { get; } = new List<ObjectId>();
        public List<ObjectId> GradingFeatureLines { get; } = new List<ObjectId>();
        public ObjectId TargetSurfaceId { get; set; }
        public ObjectId SiteId { get; set; }
    }
}
