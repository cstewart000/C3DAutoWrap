using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Geometry;
using Autodesk.Civil.DatabaseServices;

namespace C3DAutoWrap.Services
{
    internal static class GeometryHelper
    {
        public static bool TryGetEndpoints(FeatureLine fl, out Point3d start, out Point3d end)
        {
            start = Point3d.Origin;
            end = Point3d.Origin;
            var pts = fl.GetPoints(FeatureLinePointType.AllPoints);
            if (pts == null || pts.Count < 2) return false;
            start = pts[0];
            end = pts[pts.Count - 1];
            return true;
        }

        public static Vector3d HorizontalDirection(Point3d from, Point3d to)
        {
            var v = to - from;
            return new Vector3d(v.X, v.Y, 0.0).GetNormal();
        }

        public static Vector3d PerpendicularLeft(Vector3d dir)
        {
            return new Vector3d(-dir.Y, dir.X, 0.0);
        }

        public static Point3d OffsetPoint(Point3d pt, Vector3d dir, double dist)
        {
            return pt + (dir * dist);
        }

        public static ObjectId CreatePolyline3d(Transaction tr, Database db, Point3dCollection pts)
        {
            var btr = (BlockTableRecord)tr.GetObject(db.CurrentSpaceId, OpenMode.ForWrite);
            var pl = new Polyline3d(Poly3dType.SimplePoly, new Point3dCollection(), false);
            btr.AppendEntity(pl);
            tr.AddNewlyCreatedDBObject(pl, true);
            foreach (Point3d p in pts)
            {
                var vtx = new PolylineVertex3d(p);
                pl.AppendVertex(vtx);
                tr.AddNewlyCreatedDBObject(vtx, true);
            }
            return pl.ObjectId;
        }
    }
}
