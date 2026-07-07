using System;
using Autodesk.AutoCAD.ApplicationServices;

namespace C3DAutoWrap.Utils
{
    internal static class Logger
    {
        public static void Info(string message)
        {
            Write("INFO", message);
            Console.WriteLine("[C3DAutoWrap] INFO: " + message);
        }

        public static void Error(string message)
        {
            Write("ERROR", message);
            Console.WriteLine("[C3DAutoWrap] ERROR: " + message);
        }

        private static void Write(string level, string message)
        {
            var doc = Application.DocumentManager.MdiActiveDocument;
            doc?.Editor.WriteMessage("\n[C3DAutoWrap {0}] {1}", level, message);
        }
    }
}
