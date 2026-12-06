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
    internal unsafe class DungeonatAegis
    {
        private Memory _memory;
        private IAsmHook _isTheAnswerSetHook;
        private IReverseWrapper<IsTheAnswerSetDelegate> _isTheAnswerSetReverseWrapper;

        internal void Hook(IReloadedHooks hooks)
        {
            _memory = Memory.Instance;

            string dungeonatBf = "field/pack/dungeonat.bf";
            var dungeonatBfPtr = (char**)_memory.Allocate((nuint)(sizeof(nuint) * dungeonatBf.Length)).Address;
            var stringBytes = Encoding.ASCII.GetBytes(dungeonatBf);
            var stringAddress = _memory.Allocate((nuint)stringBytes.Length).Address;
            _memory.WriteRaw(stringAddress, stringBytes);
            dungeonatBfPtr = (char**)stringAddress;

            string dungeonatBfAegis = "field/pack/dungeonat_aegis.bf";
            var dungeonatBfAegisPtr = (char**)_memory.Allocate((nuint)(sizeof(nuint) * dungeonatBfAegis.Length)).Address;
            var stringBytesAegis = Encoding.ASCII.GetBytes(dungeonatBfAegis);
            var stringAddressAegis = _memory.Allocate((nuint)stringBytesAegis.Length).Address;
            _memory.WriteRaw(stringAddressAegis, stringBytesAegis);
            dungeonatBfAegisPtr = (char**)stringAddressAegis;

            Utils.SigScan("48 89 5C 24 ?? 48 8D 0D ?? ?? ?? ?? 48 89 7C 24 ?? E8 ?? ?? ?? ?? 48 C7 05 ?? ?? ?? ?? ?? ?? ?? ?? 8B 15 ?? ?? ?? ?? 48 8D 0D ?? ?? ?? ?? 8B 5C 24 20 83 C2 0E", "DungeonatAegis", address =>
            {
                nuint dungeonatBfPtrOff = (nuint)dungeonatBfPtr;
                nuint dungeonatBfAegisPtrOff = (nuint)dungeonatBfAegisPtr;
                string[] asm =
                {
                    "use64",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(IsTheAnswerSet, out _isTheAnswerSetReverseWrapper)}",
                    $"cmp rax, {(int)Scenario.Answer}",
                    "je dungeonatBfAegis",
                    "mov [rsp + 0x48], rbx",
                    $"lea rcx, [qword {dungeonatBfPtrOff}]",
                    $"{hooks.Utilities.GetAbsoluteJumpMnemonics(address + 12, true)}",
                    "label dungeonatBfAegis",
                    "mov [rsp + 0x48], rbx",
                    $"lea rcx, [qword {dungeonatBfAegisPtrOff}]",
                    $"{hooks.Utilities.GetAbsoluteJumpMnemonics(address + 12, true)}"
                };
                _isTheAnswerSetHook = hooks.CreateAsmHook(asm, address, AsmHookBehaviour.DoNotExecuteOriginal).Activate();
            });
        }
        [Function(new[] { Register.rax, Register.r13 }, Register.rax, true)]
        private delegate Scenario IsTheAnswerSetDelegate();
    }
}