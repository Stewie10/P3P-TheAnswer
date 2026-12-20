using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace p3ppc.TheAnswer.Calendar
{
    internal unsafe class SetDate
    {
        [StructLayout(LayoutKind.Explicit)]
        internal struct DateSet
        {
            [FieldOffset(0)]
            internal int unk;

            [FieldOffset(4)]
            internal byte month;

            [FieldOffset(8)]
            internal byte day;

            [FieldOffset(12)]
            internal byte time;
        }
    }
}
