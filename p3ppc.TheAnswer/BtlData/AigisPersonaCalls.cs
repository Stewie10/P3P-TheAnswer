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
    internal unsafe class AigisPersonaCalls
    {
        private Memory _memory;
        private IAsmHook _isTheAnswerSetHook;
        private IReverseWrapper<IsTheAnswerSetDelegate> _isTheAnswerSetReverseWrapper;

        internal void Hook(IReloadedHooks hooks)
        {
            _memory = Memory.Instance;

            Utils.SigScan("81 FB ?? ?? ?? ?? 74 24 81 FB ?? ?? ?? ?? 74 1C 81 FB ?? ?? ?? ?? 8D 43 FF 0F 4E C3 05 8A 03 00 00 48 8B 5C 24 ?? 48 83 C4 20 5F C3", "AigisPersonaKotone", address =>
            {
                string[] asm =
                {
                    "use64",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(IsTheAnswerSet, out _isTheAnswerSetReverseWrapper)}",
                    $"cmp rax, {(int)Scenario.Answer}",
                    "je aigisPersona",
                    "cmp ebx, 0xA9",
                    "je orpheusF",
                    "cmp ebx, 0xAE",
                    "je orpheusF",
                    "cmp ebx, 0xA9",
                    "lea eax, [rbx - 1]",
                    "cmovle eax, ebx",
                    "add eax, 0x38A",
                    "mov rbx, [rsp + 0x30]",
                    "add rsp, 0x20",
                    "pop rdi",
                    $"{hooks.Utilities.GetAbsoluteJumpMnemonics(address + 43, true)}",
                    "label orpheusF",
                    "mov eax, 0x38B",
                    "mov rbx, [rsp + 0x30]",
                    "add rsp, 0x20",
                    "pop rdi",
                    $"{hooks.Utilities.GetAbsoluteJumpMnemonics(address + 59, true)}",
                    "label aigisPersona",
                    "je aigisOrpheusF",
                    "cmp ebx, 0xAE",
                    "je aigisOrpheusF",
                    "cmp ebx, 0xA9",
                    "lea eax, [rbx - 1]",
                    "cmovle eax, ebx",
                    "add eax, 0x479",
                    "mov rbx, [rsp + 0x30]",
                    "add rsp, 0x20",
                    "pop rdi",
                    $"{hooks.Utilities.GetAbsoluteJumpMnemonics(address + 43, true)}",
                    "label aigisOrpheusF",
                    "mov eax, 0x47A",
                    "mov rbx, [rsp + 0x30]",
                    "add rsp, 0x20",
                    "pop rdi",
                    $"{hooks.Utilities.GetAbsoluteJumpMnemonics(address + 59, true)}"
                };
                _isTheAnswerSetHook = hooks.CreateAsmHook(asm, address, AsmHookBehaviour.DoNotExecuteOriginal).Activate();
            });
        }
        [Function(new[] { Register.rax, Register.r13 }, Register.rax, true)]
        private delegate Scenario IsTheAnswerSetDelegate();
    }
}