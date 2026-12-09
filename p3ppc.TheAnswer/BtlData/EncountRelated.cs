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
    internal unsafe class EncountRelated
    {
        private Memory _memory;
        private IAsmHook _isTheAnswerSetHook;
        private IReverseWrapper<IsTheAnswerSetDelegate> _isTheAnswerSetReverseWrapper;

        private float* journeyValue;
        private float* answerValue;

        internal void Hook(IReloadedHooks hooks)
        {
            _memory = Memory.Instance;

            journeyValue = (float*)_memory.Allocate((sizeof(float))).Address;
            answerValue = (float*)_memory.Allocate((sizeof(float))).Address;

            *journeyValue = 3.0f;
            *answerValue = 2.0f;

            Utils.SigScan("F3 0F 10 35 ?? ?? ?? ?? EB 08 F3 0F 10 35 ?? ?? ?? ?? 80 BB ?? ?? ?? ?? ?? 77 38 F6 83 ?? ?? ?? ?? ??", "EncountRelated", address =>
            {
                nuint journeyValuePtr = (nuint)journeyValue;
                nuint answerValuePtr = (nuint)answerValue;
                string[] asm =
                {
                    "use64",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(IsTheAnswerSet, out _isTheAnswerSetReverseWrapper)}",
                    $"cmp rax, {(int)Scenario.Answer}",
                    "je answerFloat",
                    $"movss xmm6, [qword {journeyValuePtr}]",
                    $"{hooks.Utilities.GetAbsoluteJumpMnemonics(address + 18, true)}",
                    "label answerFloat",
                    $"movss xmm6, [qword {answerValuePtr}]",
                    $"{hooks.Utilities.GetAbsoluteJumpMnemonics(address + 18, true)}",
                };
                _isTheAnswerSetHook = hooks.CreateAsmHook(asm, address, AsmHookBehaviour.DoNotExecuteOriginal).Activate();
            });
        }
        [Function(new[] { Register.rax, Register.r13 }, Register.rax, true)]
        private delegate Scenario IsTheAnswerSetDelegate();
    }
}