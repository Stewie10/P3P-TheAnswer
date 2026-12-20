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
using IReloadedHooks = Reloaded.Hooks.ReloadedII.Interfaces.IReloadedHooks;

namespace p3ppc.TheAnswer.FlowScript
{
    internal unsafe class IsTheAnswerFlow
    {
        private Memory _memory;
        private IAsmHook _isTheAnswerSetHook;
        private ReturnToFlowDelegate _returnToFlowHook;
        private IReverseWrapper<IsTheAnswerSetDelegate> _isTheAnswerSetReverseWrapper;
        private IReverseWrapper<ReturnToFlowDelegate> _returnToFlowWrapper;

        [Function(CallingConventions.Microsoft)]
        private delegate nint ReturnToFlowDelegate(nint param_1);

        internal void Hook(IReloadedHooks hooks)
        {
            _memory = Memory.Instance;

            Utils.SigScan("40 53 48 83 EC 20 48 89 CB 48 8D 0D ?? ?? ?? ?? E8 ?? ?? ?? ?? 48 8B 05 ?? ?? ?? ?? C6 40 53 00 48 89 98 ?? ?? ?? ?? 48 83 C4 20 5B C3", "ReturnToFlow", address =>
            {
                _returnToFlowHook = hooks.CreateWrapper<ReturnToFlowDelegate>(address, out _);
            });

            Utils.SigScan("31 C9 E8 B9 E6 F2 F0 B8 ?? ?? ?? ?? 48 83 C4 28 C3", "IsTheAnswerFlow", address =>
            {
                string[] asm =
                {
                    "use64",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(IsTheAnswerSet, out _isTheAnswerSetReverseWrapper)}",
                    $"cmp rax, {(int)Scenario.Answer}",
                    "je returnFlow",
                    "xor ecx, ecx",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(_returnToFlowHook, out _returnToFlowWrapper)}",
                    "jmp endLabel",
                    "label returnFlow",
                    "mov ecx, 1",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(_returnToFlowHook, out _returnToFlowWrapper)}",
                    "label endLabel"
                };

                _isTheAnswerSetHook = hooks.CreateAsmHook(asm, address, AsmHookBehaviour.DoNotExecuteOriginal).Activate();
            });
        }
        [Function(new[] { Register.rax, Register.r13 }, Register.rax, true)]
        private delegate Scenario IsTheAnswerSetDelegate();
    }
}