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
    internal unsafe class ShadowAegis
    {
        private Memory _memory;
        private IAsmHook _isTheAnswerSetHook;
        private IReverseWrapper<IsTheAnswerSetDelegate> _isTheAnswerSetReverseWrapper;

        internal void Hook(IReloadedHooks hooks)
        {
            _memory = Memory.Instance;

            string shadowBin = "field/table/shadow.bin";
            var shadowBinPtr = (char**)_memory.Allocate((nuint)(sizeof(nuint) * shadowBin.Length)).Address;
            var stringBytes = Encoding.ASCII.GetBytes(shadowBin);
            var stringAddress = _memory.Allocate((nuint)stringBytes.Length).Address;
            _memory.WriteRaw(stringAddress, stringBytes);
            shadowBinPtr = (char**)stringAddress;

            string shadowAegisBin = "field/table/shadow_aegis.bin";
            var shadowAegisBinPtr = (char**)_memory.Allocate((nuint)(sizeof(nuint) * shadowAegisBin.Length)).Address;
            var stringBytesAegis = Encoding.ASCII.GetBytes(shadowAegisBin);
            var stringAddressAegis = _memory.Allocate((nuint)stringBytesAegis.Length).Address;
            _memory.WriteRaw(stringAddressAegis, stringBytesAegis);
            shadowAegisBinPtr = (char**)stringAddressAegis;

            Utils.SigScan("48 8D 15 ?? ?? ?? ?? 33 DB 48 8D 4C 24 ?? E8 ?? ?? ?? ?? 8D 53 01 48 8D 4C 24 ?? E8 ?? ?? ?? ?? 85 C0 75 04 33 C0 EB 26 48 8D 54 24 ??", "ShadowAegis", address =>
            {
                nuint shadowBinPtrOff = (nuint)shadowBinPtr;
                nuint shadowAegisBinPtrOff = (nuint)shadowAegisBinPtr;
                string[] asm =
                {
                    "use64",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(IsTheAnswerSet, out _isTheAnswerSetReverseWrapper)}",
                    $"cmp rax, {(int)Scenario.Answer}",
                    "je shadowAegis",
                    $"lea rdx, [qword {shadowBinPtrOff}]",
                    $"{hooks.Utilities.GetAbsoluteJumpMnemonics(address + 7, true)}",
                    "label shadowAegis",
                    $"lea rdx, [qword {shadowAegisBinPtrOff}]"
                };
                _isTheAnswerSetHook = hooks.CreateAsmHook(asm, address, AsmHookBehaviour.DoNotExecuteOriginal).Activate();
            });
        }
        [Function(new[] { Register.rax, Register.r13 }, Register.rax, true)]
        private delegate Scenario IsTheAnswerSetDelegate();
    }
}