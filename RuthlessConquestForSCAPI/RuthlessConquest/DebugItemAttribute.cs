using System;
using System.Diagnostics;

namespace RuthlessConquest {
    [Conditional("DEBUG")]
    public class DebugItemAttribute : Attribute {
        public int Precision = 3;

        public string Unit;
    }
}