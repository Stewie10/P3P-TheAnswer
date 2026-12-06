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

namespace p3ppc.TheAnswer.TblFiles
{
    internal unsafe class DungeonTables
    {
        private Memory _memory;
        private IAsmHook _isTheAnswerSetHook;
        private MemFillUnkDelegate _memFillUnkHook;
        private IReverseWrapper<IsTheAnswerSetDelegate> _isTheAnswerSetReverseWrapper;
        private IReverseWrapper<MemFillUnkDelegate> _memFillUnkWrapper;

        [Function(CallingConventions.Microsoft)]
        private delegate void MemFillUnkDelegate();

        internal void Hook(IReloadedHooks hooks)
        {
            _memory = Memory.Instance;

            string dungeonAT = "field/table/dungeonAT.bin";
            var dungeonATPtr = (char**)_memory.Allocate((nuint)(sizeof(nuint) * dungeonAT.Length)).Address;
            var stringBytes = Encoding.ASCII.GetBytes(dungeonAT);
            var stringAddress = _memory.Allocate((nuint)stringBytes.Length).Address;
            _memory.WriteRaw(stringAddress, stringBytes);
            dungeonATPtr = (char**)stringAddress;

            string dungeonFES = "field/table/dungeonFES.bin";
            var dungeonFESPtr = (char**)_memory.Allocate((nuint)(sizeof(nuint) * dungeonFES.Length)).Address;
            var stringBytesFES = Encoding.ASCII.GetBytes(dungeonFES);
            var stringAddressFES = _memory.Allocate((nuint)stringBytesFES.Length).Address;
            _memory.WriteRaw(stringAddressFES, stringBytesFES);
            dungeonFESPtr = (char**)stringAddressFES;

            Utils.SigScan("FF 25 84 9A 19 00", "MemFillUnk", address =>
            {
                _memFillUnkHook = hooks.CreateWrapper<MemFillUnkDelegate>(address, out _);
            });

            Utils.SigScan("39 7B 04 75 09 48 8D 15 ?? ?? ?? ?? EB 1C 8B 15 ?? ?? ?? ?? 48 8D 0D ?? ?? ?? ?? 83 C2 0D E8 ?? ?? ?? ?? 48 8D 15 ?? ?? ?? ??", "DungeonTables", address =>
            {
                nuint dungeonATPtrOff = (nuint)dungeonATPtr;
                nuint dungeonFESPtrOff = (nuint)dungeonFESPtr;
                string[] asm =
                {
                    "use64",
                    "cmp [rbx + 4], edi",
                    "jne dungeonFES",
                    $"lea rdx, [qword {dungeonATPtrOff}]",
                    "jmp loadFile",
                    "label dungeonFES",
                    $"lea rdx, [qword {dungeonFESPtrOff}]",
                    "label loadFile",
                    $"{hooks.Utilities.GetAbsoluteJumpMnemonics(address + 42, true)}"
                };
                _isTheAnswerSetHook = hooks.CreateAsmHook(asm, address, AsmHookBehaviour.DoNotExecuteOriginal).Activate();
            });

            Utils.SigScan("48 8D 15 ?? ?? ?? ?? 48 8D 4C 24 ?? E8 ?? ?? ?? ?? 48 8D 54 24 ?? 48 8D 4C 24 ?? E8 ?? ?? ?? ?? 48 8B F0 8B 44 24 20", "DungeonTables2", address =>
            {
                nuint dungeonATPtrOff = (nuint)dungeonATPtr;
                nuint dungeonFESPtrOff = (nuint)dungeonFESPtr;
                string[] asm =
                {
                    "use64",
                    "mov r13, rdi",
                    "mov rdi, rbp",
                    "cmp [rbx + 4], edi",
                    "jne dungeonFES",
                    $"lea rdx, [qword {dungeonATPtrOff}]",
                    "jmp loadFile",
                    "label dungeonFES",
                    $"lea rdx, [qword {dungeonFESPtrOff}]",
                    "label loadFile",
                    "mov rdi, r13"
                };
                _isTheAnswerSetHook = hooks.CreateAsmHook(asm, address, AsmHookBehaviour.DoNotExecuteOriginal).Activate();
            });

            Utils.SigScan("8D 53 01 48 8D 4C 24 ?? E8 ?? ?? ?? ?? 85 C0 75 04 33 C0 EB 26 48 8D 54 24 ??", "FixShadowBinCrash", address =>
            {
                string[] asm =
                {
                    "use64",
                    $"{hooks.Utilities.GetAbsoluteJumpMnemonics(address + 21, true)}"

                };
                _isTheAnswerSetHook = hooks.CreateAsmHook(asm, address, AsmHookBehaviour.DoNotExecuteOriginal).Activate();
            });
        }
        [Function(new[] { Register.rax, Register.r13 }, Register.rax, true)]
        private delegate Scenario IsTheAnswerSetDelegate();
    }
}