using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using static p3ppc.TheAnswer.FieldOffsets.LoadFile;
using static p3ppc.TheAnswer.KwlnTask.KwlnTaskP3P;

namespace p3ppc.TheAnswer.Calendar
{
    internal unsafe class GojituDrawDateWork
    {
        [StructLayout(LayoutKind.Explicit)]
        internal struct GojituDrawWork
        {
            [FieldOffset(0)]
            internal ushort unk;

            [FieldOffset(2)]
            internal ushort state;

            [FieldOffset(4)]
            internal int unk2;

            [FieldOffset(8)]
            internal int unk3;

            [FieldOffset(16)]
            internal KwlnTaskk* destroy;

            [FieldOffset(24)]
            internal FileData* sprFile;

            [FieldOffset(32)]
            internal long unk8;

            [FieldOffset(40)]
            internal long unk9;

            [FieldOffset(48)]
            internal int month;

            [FieldOffset(52)]
            internal int day;

            [FieldOffset(56)]
            internal uint time;

            [FieldOffset(60)]
            internal int unk10;
        }
    }
}
