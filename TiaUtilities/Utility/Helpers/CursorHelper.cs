using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TiaUtilities.Utility.Helpers
{
    public static class CursorHelper
    {
        private static Point oldPoint;
        private static Cursor? oldCursor;
        private static Cursor? newCursor;

        public static void Change(Cursor cursor)
        {
            CursorHelper.oldPoint = Cursor.Position;
            CursorHelper.oldCursor = Cursor.Current;

            newCursor = cursor;
            Cursor.Current = newCursor;
        }

        public static void Restore()
        {
            if (oldCursor == null || newCursor == null) {
                oldPoint = Point.Empty;
                return;
            }

            if(Cursor.Current == newCursor)
            {
                Cursor.Current = oldCursor;
            }

            oldPoint = Point.Empty;
        }
    }
}
