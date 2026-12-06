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

namespace p3ppc.TheAnswer.Dungeon
{
    internal unsafe class DngInitAegis
    {
        private Memory _memory;
        private IAsmHook _isTheAnswerSetHook;
        private IReverseWrapper<IsTheAnswerSetDelegate> _isTheAnswerSetReverseWrapper;

        internal void Hook(IReloadedHooks hooks)
        {
            _memory = Memory.Instance;

            string dngInit = "field/pack/dng_init.pac";
            var dngInitPtr = (char**)_memory.Allocate((nuint)(sizeof(nuint) * dngInit.Length)).Address;
            var stringBytes = Encoding.ASCII.GetBytes(dngInit);
            var stringAddress = _memory.Allocate((nuint)stringBytes.Length).Address;
            _memory.WriteRaw(stringAddress, stringBytes);
            dngInitPtr = (char**)stringAddress;

            string dngInitAegis = "field/pack/dng_init_aegis.pac";
            var dngInitAegisPtr = (char**)_memory.Allocate((nuint)(sizeof(nuint) * dngInitAegis.Length)).Address;
            var stringBytesAegis = Encoding.ASCII.GetBytes(dngInitAegis);
            var stringAddressAegis = _memory.Allocate((nuint)stringBytesAegis.Length).Address;
            _memory.WriteRaw(stringAddressAegis, stringBytesAegis);
            dngInitAegisPtr = (char**)stringAddressAegis;

            Utils.SigScan("8B 15 ?? ?? ?? ?? 81 F2 ?? ?? ?? ?? 48 8D 0D ?? ?? ?? ?? E8 ?? ?? ?? ?? 48 89 C3 48 89 5F 18", "dngInitAegisAutoDungeon", address =>
            {
                nuint dngInitPtrOff = (nuint)dngInitPtr;
                nuint dngInitAegisPtrOff = (nuint)dngInitAegisPtr;
                string[] asm =
                {
                    "use64",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(IsTheAnswerSet, out _isTheAnswerSetReverseWrapper)}",
                    $"cmp rax, {(int)Scenario.Answer}",
                    "je dngInitAegis",
                    "mov edx, 1",
                    $"lea rcx, [qword {dngInitPtrOff}]",
                    $"{hooks.Utilities.GetAbsoluteJumpMnemonics(address + 19, true)}",
                    "label dngInitAegis",
                    "mov edx, 1",
                    $"lea rcx, [qword {dngInitAegisPtrOff}]",
                    $"{hooks.Utilities.GetAbsoluteJumpMnemonics(address + 19, true)}"
                };
                _isTheAnswerSetHook = hooks.CreateAsmHook(asm, address, AsmHookBehaviour.DoNotExecuteOriginal).Activate();
            });

            Utils.SigScan("BA ?? ?? ?? ?? 48 8D 0D ?? ?? ?? ?? E8 ?? ?? ?? ?? 48 89 C1 8B 47 04", "dngInitAegis2", address =>
            {
                nuint dngInitPtrOff = (nuint)dngInitPtr;
                nuint dngInitAegisPtrOff = (nuint)dngInitAegisPtr;
                string[] asm =
                {
                    "use64",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(IsTheAnswerSet, out _isTheAnswerSetReverseWrapper)}",
                    $"cmp rax, {(int)Scenario.Answer}",
                    "je dngInitAegis",
                    "mov edx, 1",
                    $"lea rcx, [qword {dngInitPtrOff}]",
                    $"{hooks.Utilities.GetAbsoluteJumpMnemonics(address + 12, true)}",
                    "label dngInitAegis",
                    "mov edx, 1",
                    $"lea rcx, [qword {dngInitAegisPtrOff}]",
                    $"{hooks.Utilities.GetAbsoluteJumpMnemonics(address + 12, true)}"
                };
                _isTheAnswerSetHook = hooks.CreateAsmHook(asm, address, AsmHookBehaviour.DoNotExecuteOriginal).Activate();
            });

            Utils.SigScan("48 83 EC 28 48 8D 0D ?? ?? ?? ?? E8 ?? ?? ?? ?? BA ?? ?? ?? ?? 48 8D 0D ?? ?? ?? ?? 48 83 C4 28 E9 ?? ?? ?? ??", "dngInitAegis3", address =>
            {
                nuint dngInitPtrOff = (nuint)dngInitPtr;
                nuint dngInitAegisPtrOff = (nuint)dngInitAegisPtr;
                string[] asm =
                {
                    "use64",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(IsTheAnswerSet, out _isTheAnswerSetReverseWrapper)}",
                    $"cmp rax, {(int)Scenario.Answer}",
                    "je dngInitAegis",
                    "mov edx, 1",
                    $"lea rcx, [qword {dngInitPtrOff}]",
                    $"{hooks.Utilities.GetAbsoluteJumpMnemonics(address + 28, true)}",
                    "label dngInitAegis",
                    "mov edx, 1",
                    $"lea rcx, [qword {dngInitAegisPtrOff}]",
                    $"{hooks.Utilities.GetAbsoluteJumpMnemonics(address + 28, true)}"
                };
                _isTheAnswerSetHook = hooks.CreateAsmHook(asm, address + 16, AsmHookBehaviour.DoNotExecuteOriginal).Activate();
            });
        }
        [Function(new[] { Register.rax, Register.r13 }, Register.rax, true)]
        private delegate Scenario IsTheAnswerSetDelegate();
    }
}