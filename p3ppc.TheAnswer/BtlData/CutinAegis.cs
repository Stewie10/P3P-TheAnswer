using Reloaded.Hooks.Definitions;
using Reloaded.Hooks.Definitions.Enums;
using Reloaded.Hooks.Definitions.X64;
using Reloaded.Memory.SigScan.ReloadedII.Interfaces;
using Reloaded.Memory;
using Reloaded.Mod.Interfaces;
using System;
using System.Text;
using static p3ppc.TheAnswer.Enums.ScenarioMode;
using static p3ppc.TheAnswer.IsTheAnswer;
using static Reloaded.Hooks.Definitions.X64.FunctionAttribute;
using IReloadedHooks = Reloaded.Hooks.ReloadedII.Interfaces.IReloadedHooks;

namespace p3ppc.TheAnswer.BtlData
{
    internal unsafe class CutinAegis
    {
        private Memory _memory;
        private IAsmHook _isTheAnswerSetHook;
        private FemcDelegate _femcHook;
        private IReverseWrapper<IsTheAnswerSetDelegate> _isTheAnswerSetReverseWrapper;
        private IReverseWrapper<FemcDelegate> _femcWrapper;

        [Function(CallingConventions.Microsoft)]
        private delegate bool FemcDelegate();

        private byte* movByte;
        private byte* addByte;

        internal void Hook(IReloadedHooks hooks)
        {
            _memory = Memory.Instance;
            string BOKOCutin = "battle/cutin/syoudaku/BOKO_SD_%X.EPL";
            var BOKOCutinPtr = (char**)_memory.Allocate((nuint)(sizeof(nuint) * BOKOCutin.Length)).Address;
            var stringBytes = Encoding.ASCII.GetBytes(BOKOCutin);
            var stringAddress = _memory.Allocate((nuint)stringBytes.Length).Address;
            _memory.WriteRaw(stringAddress, stringBytes);
            BOKOCutinPtr = (char**)stringAddress;

            string SYKNCutin = "battle/cutin/syoukan/SYKN_%X.EPL";
            var SYKNCutinPtr = (char**)_memory.Allocate((nuint)(sizeof(nuint) * SYKNCutin.Length)).Address;
            var stringBytesSYKN = Encoding.ASCII.GetBytes(SYKNCutin);
            var stringAddressSYKN = _memory.Allocate((nuint)stringBytesSYKN.Length).Address;
            _memory.WriteRaw(stringAddressSYKN, stringBytesSYKN);
            SYKNCutinPtr = (char**)stringAddressSYKN;

            string TUGKCutin = "battle/cutin/syoudaku/TUGK_SD_%X.EPL";
            var TUGKCutinPtr = (char**)_memory.Allocate((nuint)(sizeof(nuint) * TUGKCutin.Length)).Address;
            var stringBytesTUGK = Encoding.ASCII.GetBytes(TUGKCutin);
            var stringAddressTUGK = _memory.Allocate((nuint)stringBytesTUGK.Length).Address;
            _memory.WriteRaw(stringAddressTUGK, stringBytesTUGK);
            TUGKCutinPtr = (char**)stringAddressTUGK;

            string BOKOCutinAGS = "battle/cutin/syoudaku/AGS_BOKO_SD_%X.EPL";
            var BOKOCutinAGSPtr = (char**)_memory.Allocate((nuint)(sizeof(nuint) * BOKOCutinAGS.Length)).Address;
            var stringBytesAGS = Encoding.ASCII.GetBytes(BOKOCutinAGS);
            var stringAddressAGS = _memory.Allocate((nuint)stringBytesAGS.Length).Address;
            _memory.WriteRaw(stringAddressAGS, stringBytesAGS);
            BOKOCutinAGSPtr = (char**)stringAddressAGS;

            string SYKNCutinAGS = "battle/cutin/syoukan/AGS_SYKN_%X.EPL";
            var SYKNCutinAGSPtr = (char**)_memory.Allocate((nuint)(sizeof(nuint) * SYKNCutinAGS.Length)).Address;
            var stringBytesSYKNAGS = Encoding.ASCII.GetBytes(SYKNCutinAGS);
            var stringAddressSYKNAGS = _memory.Allocate((nuint)stringBytesSYKNAGS.Length).Address;
            _memory.WriteRaw(stringAddressSYKNAGS, stringBytesSYKNAGS);
            SYKNCutinAGSPtr = (char**)stringAddressSYKNAGS;

            string TUGKCutinAGS = "battle/cutin/syoudaku/AGS_TUGK_SD_%X.EPL";
            var TUGKCutinAGSPtr = (char**)_memory.Allocate((nuint)(sizeof(nuint) * TUGKCutinAGS.Length)).Address;
            var stringBytesTUGKAGS = Encoding.ASCII.GetBytes(TUGKCutinAGS);
            var stringAddressTUGKAGS = _memory.Allocate((nuint)stringBytesTUGKAGS.Length).Address;
            _memory.WriteRaw(stringAddressTUGKAGS, stringBytesTUGKAGS);
            TUGKCutinAGSPtr = (char**)stringAddressTUGKAGS;

            string cutinBin = "battle/cutin/cutin%d.bin";
            var cutinBinPtr = (char**)_memory.Allocate((nuint)(sizeof(nuint) * cutinBin.Length)).Address;
            var stringBytesCutinBin = Encoding.ASCII.GetBytes(cutinBin);
            var stringAddressCutinBin = _memory.Allocate((nuint)stringBytesCutinBin.Length).Address;
            _memory.WriteRaw(stringAddressCutinBin, stringBytesCutinBin);
            cutinBinPtr = (char**)stringAddressCutinBin;

            string cutinfBin = "battle/cutin/cutin4f.bin";
            var cutinfBinPtr = (char**)_memory.Allocate((nuint)(sizeof(nuint) * cutinfBin.Length)).Address;
            var stringBytesCutinfBin = Encoding.ASCII.GetBytes(cutinfBin);
            var stringAddressCutinfBin = _memory.Allocate((nuint)stringBytesCutinfBin.Length).Address;
            _memory.WriteRaw(stringAddressCutinfBin, stringBytesCutinfBin);
            cutinfBinPtr = (char**)stringAddressCutinfBin;

            string cutinBinAGS = "battle/cutin/AGS_cutin%d.bin";
            var cutinBinAGSPtr = (char**)_memory.Allocate((nuint)(sizeof(nuint) * cutinBinAGS.Length)).Address;
            var stringBytesCutinBinAGS = Encoding.ASCII.GetBytes(cutinBinAGS);
            var stringAddressCutinBinAGS = _memory.Allocate((nuint)stringBytesCutinBinAGS.Length).Address;
            _memory.WriteRaw(stringAddressCutinBinAGS, stringBytesCutinBinAGS);
            cutinBinAGSPtr = (char**)stringAddressCutinBinAGS;

            string cutinfBinAGS = "battle/cutin/AGS_cutin4f.bin";
            var cutinfBinAGSPtr = (char**)_memory.Allocate((nuint)(sizeof(nuint) * cutinfBinAGS.Length)).Address;
            var stringBytesCutinfBinAGS = Encoding.ASCII.GetBytes(cutinfBinAGS);
            var stringAddressCutinfBinAGS = _memory.Allocate((nuint)stringBytesCutinfBinAGS.Length).Address;
            _memory.WriteRaw(stringAddressCutinfBinAGS, stringBytesCutinfBinAGS);
            cutinfBinAGSPtr = (char**)stringAddressCutinfBinAGS;

            string SYKNCutinAGS2 = "battle/cutin/syoukan/AGS2_SYKN_%X.EPL";
            var SYKNCutinAGS2Ptr = (char**)_memory.Allocate((nuint)(sizeof(nuint) * SYKNCutinAGS2.Length)).Address;
            var stringBytesSYKNAGS2 = Encoding.ASCII.GetBytes(SYKNCutinAGS2);
            var stringAddressSYKNAGS2 = _memory.Allocate((nuint)stringBytesSYKNAGS2.Length).Address;
            _memory.WriteRaw(stringAddressSYKNAGS2, stringBytesSYKNAGS2);
            SYKNCutinAGS2Ptr = (char**)stringAddressSYKNAGS2;

            string cutinBinAGS2 = "battle/cutin/AGS2_cutin%d.bin";
            var cutinBinAGS2Ptr = (char**)_memory.Allocate((nuint)(sizeof(nuint) * cutinBinAGS2.Length)).Address;
            var stringBytesCutinBinAGS2 = Encoding.ASCII.GetBytes(cutinBinAGS2);
            var stringAddressCutinBinAGS2 = _memory.Allocate((nuint)stringBytesCutinBinAGS2.Length).Address;
            _memory.WriteRaw(stringAddressCutinBinAGS2, stringBytesCutinBinAGS2);
            cutinBinAGS2Ptr = (char**)stringAddressCutinBinAGS2;

            string cutinfBinAGS2 = "battle/cutin/AGS2_cutin4f.bin";
            var cutinfBinAGS2Ptr = (char**)_memory.Allocate((nuint)(sizeof(nuint) * cutinfBinAGS2.Length)).Address;
            var stringBytesCutinfBinAGS2 = Encoding.ASCII.GetBytes(cutinfBinAGS2);
            var stringAddressCutinfBinAGS2 = _memory.Allocate((nuint)stringBytesCutinfBinAGS2.Length).Address;
            _memory.WriteRaw(stringAddressCutinfBinAGS2, stringBytesCutinfBinAGS2);
            cutinfBinAGS2Ptr = (char**)stringAddressCutinfBinAGS2;

            movByte = (byte*)_memory.Allocate((sizeof(byte))).Address;
            addByte = (byte*)_memory.Allocate((sizeof(byte))).Address;

            *movByte = 0x31;
            *addByte = 0xB8;

            Utils.SigScan("48 83 EC 28 48 8D 0D ?? ?? ?? ?? E8 ?? ?? ?? ?? 0F B6 05 45 AD 10 03 C1 E8 07 48 83 C4 28 C3", "IsFemc", address =>
            {
                _femcHook = hooks.CreateWrapper<FemcDelegate>(address, out _);
            });

            Utils.SigScan("48 8D 15 ?? ?? ?? ?? EB 07 48 8D 15 ?? ?? ?? ?? 44 0F BF 43 ?? 48 8D 4C 24 ?? E8 ?? ?? ?? ?? 31 D2", "syoudakuAegisTugk", address =>
            {
                nuint TUGKCutinPtrOff = (nuint)TUGKCutinPtr;
                nuint TUGKCutinAGSPtrOff = (nuint)TUGKCutinAGSPtr;
                string[] asm =
                {
                    "use64",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(IsTheAnswerSet, out _isTheAnswerSetReverseWrapper)}",
                    $"cmp rax, {(int)Scenario.Answer}",
                    "je AegisSyoudakuTugk",
                    $"lea rdx, [qword {TUGKCutinPtrOff}]",
                    $"{hooks.Utilities.GetAbsoluteJumpMnemonics(address + 7, true)}",
                    "label AegisSyoudakuTugk",
                    $"lea rdx, [qword {TUGKCutinAGSPtrOff}]"
                };
                _isTheAnswerSetHook = hooks.CreateAsmHook(asm, address, AsmHookBehaviour.DoNotExecuteOriginal).Activate();
            });

            Utils.SigScan("48 8D 15 ?? ?? ?? ?? 44 0F BF 43 ?? 48 8D 4C 24 ?? E8 ?? ?? ?? ?? 31 D2", "syoudakuAegisBoko", address =>
            {
                nuint BOKOCutinPtrOff = (nuint)BOKOCutinPtr;
                nuint BOKOCutinAGSPtrOff = (nuint)BOKOCutinAGSPtr;
                string[] asm =
                {
                    "use64",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(IsTheAnswerSet, out _isTheAnswerSetReverseWrapper)}",
                    $"cmp rax, {(int)Scenario.Answer}",
                    "je AegisSyoudakuBoko",
                    $"lea rdx, [qword {BOKOCutinPtrOff}]",
                    $"{hooks.Utilities.GetAbsoluteJumpMnemonics(address + 7, true)}",
                    "label AegisSyoudakuBoko",
                    $"lea rdx, [qword {BOKOCutinAGSPtrOff}]"
                };
                _isTheAnswerSetHook = hooks.CreateAsmHook(asm, address, AsmHookBehaviour.DoNotExecuteOriginal).Activate();
            });

            Utils.SigScan("0F B7 43 02 66 83 F8 0B 7D 2A 66 83 F8 01 75 1D E8 ?? ?? ?? ?? 8A 0D ?? ?? ?? ?? 00 0D ?? ?? ?? ?? 85 C0 74 08 41 B8 ?? ?? ?? ??", "SYKNAegis", address =>
            {
                nuint SYKNCutinPtrOff = (nuint)SYKNCutinPtr;
                nuint SYKNCutinAGSPtrOff = (nuint)SYKNCutinAGSPtr;
                nuint movByteOff = (nuint)movByte;
                nuint addByteOff = (nuint)addByte;
                string[] asm =
                {
                    "use64",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(IsTheAnswerSet, out _isTheAnswerSetReverseWrapper)}",
                    $"cmp rax, {(int)Scenario.Answer}",
                    "je AegisSYKN",
                    "movzx eax, word [rbx + 2]",
                    "cmp ax, 0xB",
                    "jnl skipFemc",
                    "cmp ax, 1",
                    "jne getSYKNFile",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(_femcHook, out _femcWrapper)}",
                    $"mov cl, byte [{movByteOff}]",
                    $"add byte [{addByteOff}], cl",
                    "test eax, eax",
                    "je getSYKNFile",
                    "mov r8d, 0x63",
                    "jmp SYKNFile",
                    "label getSYKNFile",
                    "movsx r8d, word [rbx + 2]",
                    "jmp SYKNFile",
                    "label skipFemc",
                    "movsx r8d, ax",
                    "label SYKNFile",
                    $"lea rdx, [qword {SYKNCutinPtrOff}]",
                    "lea rcx, [rsp + 0x20]",
                    $"{hooks.Utilities.GetAbsoluteJumpMnemonics(address + 68, true)}",
                    "label AegisSYKN",
                    "movzx eax, word [rbx + 2]",
                    "cmp ax, 0xB",
                    "jnl skipFemcAegis",
                    "cmp ax, 1",
                    "jne getSYKNFileAegis",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(_femcHook, out _femcWrapper)}",
                    $"mov cl, byte [{movByteOff}]",
                    $"add byte [{addByteOff}], cl",
                    "test eax, eax",
                    "je getSYKNFileAegis",
                    "mov r8d, 0x63",
                    "jmp SYKNFileAegis",
                    "label getSYKNFileAegis",
                    "movsx r8d, word [rbx + 2]",
                    "jmp SYKNFileAegis",
                    "label skipFemcAegis",
                    "movsx r8d, ax",
                    "label SYKNFileAegis",
                    $"lea rdx, [qword {SYKNCutinAGSPtrOff}]",
                    "lea rcx, [rsp + 0x20]",
                    $"{hooks.Utilities.GetAbsoluteJumpMnemonics(address + 68, true)}"
                };
                _isTheAnswerSetHook = hooks.CreateAsmHook(asm, address, AsmHookBehaviour.DoNotExecuteOriginal).Activate();
            });

            Utils.SigScan("41 B8 ?? ?? ?? ?? 48 8D 15 ?? ?? ?? ?? 48 8D 4C 24 ?? E8 ?? ?? ?? ?? 31 D2 48 8D 4C 24 ?? E8 ?? ?? ?? ?? EB 57", "CutinAegis", address =>
            {
                nuint cutinBinPtrOff = (nuint)cutinBinPtr;
                nuint cutinBinAGSPtrOff = (nuint)cutinBinAGSPtr;
                nuint cutinBinAGS2PtrOff = (nuint)cutinBinAGS2Ptr;
                string[] asm =
                {
                    "use64",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(IsTheAnswerSet, out _isTheAnswerSetReverseWrapper)}",
                    $"cmp rax, {(int)Scenario.Answer}",
                    "je AegisCutin4",
                    "mov r8d, 2",
                    $"lea rdx, [qword {cutinBinPtrOff}]",
                    $"{hooks.Utilities.GetAbsoluteJumpMnemonics(address + 13, true)}",
                    "label AegisCutin4",
                    "mov r8d, 2",
                    $"lea rdx, [qword {cutinBinAGSPtrOff}]",
                    $"{hooks.Utilities.GetAbsoluteJumpMnemonics(address + 13, true)}"
                };
                _isTheAnswerSetHook = hooks.CreateAsmHook(asm, address, AsmHookBehaviour.DoNotExecuteOriginal).Activate();
            });

            Utils.SigScan("E8 ?? ?? ?? ?? 85 C0 74 18 83 FF 04 75 13 48 8D 15 ?? ?? ?? ??", "Cutin4Aegis", address =>
            {
                nuint cutinBinPtrOff = (nuint)cutinBinPtr;
                nuint cutinBinAGSPtrOff = (nuint)cutinBinAGSPtr;
                nuint cutinBinAGS2PtrOff = (nuint)cutinBinAGS2Ptr;
                nuint cutinfBinPtrOff = (nuint)cutinfBinPtr;
                nuint cutinfBinAGSPtrOff = (nuint)cutinfBinAGSPtr;
                nuint cutinfBinAGS2PtrOff = (nuint)cutinfBinAGS2Ptr;
                string[] asm =
                {
                    "use64",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(IsTheAnswerSet, out _isTheAnswerSetReverseWrapper)}",
                    $"cmp rax, {(int)Scenario.Answer}",
                    "je AegisCutin4f",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(_femcHook, out _femcWrapper)}",
                    "test eax, eax",
                    "je cutin4",
                    "cmp edi, 4",
                    "jne cutin4",
                    $"lea rdx, [qword {cutinfBinPtrOff}]",
                    $"{hooks.Utilities.GetAbsoluteJumpMnemonics(address + 21, true)}",
                    "label cutin4",
                    "mov r8d, edi",
                    $"lea rdx, [qword {cutinBinPtrOff}]",
                    $"{hooks.Utilities.GetAbsoluteJumpMnemonics(address + 43, true)}",
                    "label AegisCutin4f",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(_femcHook, out _femcWrapper)}",
                    "test eax, eax",
                    "je cutin4AGS",
                    "cmp edi, 4",
                    "jne cutin4AGS",
                    $"lea rdx, [qword {cutinfBinAGSPtrOff}]",
                    $"{hooks.Utilities.GetAbsoluteJumpMnemonics(address + 21, true)}",
                    "label cutin4AGS",
                    "mov r8d, edi",
                    $"lea rdx, [qword {cutinBinAGSPtrOff}]",
                    $"{hooks.Utilities.GetAbsoluteJumpMnemonics(address + 43, true)}"
                };
                _isTheAnswerSetHook = hooks.CreateAsmHook(asm, address, AsmHookBehaviour.DoNotExecuteOriginal).Activate();
            });
        }
        [Function(new[] { Register.rax, Register.r13 }, Register.rax, true)]
        private delegate Scenario IsTheAnswerSetDelegate();
    }
}