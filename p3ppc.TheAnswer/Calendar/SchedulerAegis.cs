using Reloaded.Hooks.Definitions;
using Reloaded.Hooks.Definitions.Enums;
using Reloaded.Hooks.Definitions.X64;
using Reloaded.Memory;
using Reloaded.Memory.SigScan.ReloadedII.Interfaces;
using Reloaded.Mod.Interfaces;
using System;
using System.Text;
using static p3ppc.TheAnswer.Enums.ScenarioMode;
using static p3ppc.TheAnswer.IsTheAnswer;
using static Reloaded.Hooks.Definitions.X64.FunctionAttribute;
using static System.Runtime.InteropServices.JavaScript.JSType;
using IReloadedHooks = Reloaded.Hooks.ReloadedII.Interfaces.IReloadedHooks;

namespace p3ppc.TheAnswer.Calendar
{
    internal unsafe class SchedulerAegis
    {
        private Memory _memory;
        private IAsmHook _isTheAnswerSetHook;
        private StringFormatDelegate _stringFormatHook;
        private IReverseWrapper<IsTheAnswerSetDelegate> _isTheAnswerSetReverseWrapper;
        private IReverseWrapper<StringFormatDelegate> _stringFormatWrapper;

        [Function(CallingConventions.Microsoft)]
        private delegate nint StringFormatDelegate(nint param_1, string path, int id);

        private int* schedulerDefaultValue;

        internal void Hook(IReloadedHooks hooks)
        {
            _memory = Memory.Instance;

            string schedularFile = "scheduler/scheduler_%02d.bf";
            var schedularFilePtr = (char**)_memory.Allocate((nuint)(sizeof(nuint) * schedularFile.Length)).Address;
            var stringBytes = Encoding.ASCII.GetBytes(schedularFile);
            var stringAddress = _memory.Allocate((nuint)stringBytes.Length).Address;
            _memory.WriteRaw(stringAddress, stringBytes);
            schedularFilePtr = (char**)stringAddress;

            string schedularFileAegis = "scheduler/scheduler_%02d_aegis.bf";
            var schedularFileAegisPtr = (char**)_memory.Allocate((nuint)(sizeof(nuint) * schedularFileAegis.Length)).Address;
            var stringBytesAegis = Encoding.ASCII.GetBytes(schedularFileAegis);
            var stringAddressAegis = _memory.Allocate((nuint)stringBytesAegis.Length).Address;
            _memory.WriteRaw(stringAddressAegis, stringBytesAegis);
            schedularFileAegisPtr = (char**)stringAddressAegis;

            schedulerDefaultValue = (int*)_memory.Allocate((sizeof(int))).Address;

            *schedulerDefaultValue = -1;

            Utils.SigScan("48 89 54 24 ?? 4C 89 44 24 ?? 4C 89 4C 24 ?? 53 56 57 48 83 EC 30 48 8B F9 48 8D 0D ?? ?? ?? ?? E8 ?? ?? ?? ?? 48 8B 5C 24 ?? 48 8D 74 24 ?? E8 ?? ?? ?? ??", "StringFormat", address =>
            {
                _stringFormatHook = hooks.CreateWrapper<StringFormatDelegate>(address, out _);
            });

            Utils.SigScan("85 C0 0F 84 ?? ?? ?? ?? 44 8B 05 ?? ?? ?? ?? 48 8D 15 ?? ?? ?? ?? 48 8D 4D B0 E8 ?? ?? ?? ?? 48 8B 05 ?? ?? ?? ?? 48 8D 4D B0 33 D2", "SchedulerAegis1AnswerSet", address => //This is due to sex select softlocking
            {
                string[] asm =
                {
                    "use64",
                    "test eax, eax",
                    "je skipFiles",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(IsTheAnswerSet, out _isTheAnswerSetReverseWrapper)}",
                    $"{hooks.Utilities.GetAbsoluteJumpMnemonics(address + 8, true)}",
                    "label skipFiles",
                    $"{hooks.Utilities.GetAbsoluteJumpMnemonics(address + 283, true)}"
                };
                _isTheAnswerSetHook = hooks.CreateAsmHook(asm, address, AsmHookBehaviour.DoNotExecuteOriginal).Activate();
            });

            Utils.SigScan("48 8D 15 ?? ?? ?? ?? 48 8D 4D B0 E8 ?? ?? ?? ?? 48 8B 05 ?? ?? ?? ?? 48 8D 4D B0 33 D2 48 63 B0 ?? ?? ?? ??", "SchedulerAegis1", address =>
            {
                nuint schedularFilePtrOff = (nuint)schedularFilePtr;
                nuint schedularFileAegisPtrOff = (nuint)schedularFileAegisPtr;
                string[] asm =
                {
                    "use64",
                    $"cmp rax, {(int)Scenario.Answer}",
                    "je AegisScheduler",
                    $"lea rdx, [qword {schedularFilePtrOff}]",
                    $"{hooks.Utilities.GetAbsoluteJumpMnemonics(address + 7, true)}",
                    "label AegisScheduler",
                    $"lea rdx, [qword {schedularFileAegisPtrOff}]"
                };
                _isTheAnswerSetHook = hooks.CreateAsmHook(asm, address, AsmHookBehaviour.DoNotExecuteOriginal).Activate();
            });

            Utils.SigScan("74 15 8B 15 ?? ?? ?? ?? 48 8D 0D ?? ?? ?? ?? 83 C2 02 E8 ?? ?? ?? ?? 44 8B C7", "SchedulerAegis2AnswerSet", address => //This is due to sex select softlocking
            {
                string[] asm =
                {
                    "use64",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(IsTheAnswerSet, out _isTheAnswerSetReverseWrapper)}",
                    $"{hooks.Utilities.GetAbsoluteJumpMnemonics(address + 23, true)}"
                };
                _isTheAnswerSetHook = hooks.CreateAsmHook(asm, address, AsmHookBehaviour.DoNotExecuteOriginal).Activate();
            });

            Utils.SigScan("48 8D 15 ?? ?? ?? ?? 48 8D 4D B0 E8 ?? ?? ?? ?? 33 D2 48 8D 4D B0 E8 ?? ?? ?? ?? BE ?? ?? ?? ?? 89 33", "SchedulerAegis2", address =>
            {
                nuint schedularFilePtrOff = (nuint)schedularFilePtr;
                nuint schedularFileAegisPtrOff = (nuint)schedularFileAegisPtr;
                string[] asm =
                {
                    "use64",
                    $"cmp rax, {(int)Scenario.Answer}",
                    "je AegisScheduler",
                    $"lea rdx, [qword {schedularFilePtrOff}]",
                    $"{hooks.Utilities.GetAbsoluteJumpMnemonics(address + 7, true)}",
                    "label AegisScheduler",
                    $"lea rdx, [qword {schedularFileAegisPtrOff}]"
                };
                _isTheAnswerSetHook = hooks.CreateAsmHook(asm, address, AsmHookBehaviour.DoNotExecuteOriginal).Activate();
            });
        }
        [Function(new[] { Register.rax, Register.r13 }, Register.rax, true)]
        private delegate Scenario IsTheAnswerSetDelegate();
    }
}
