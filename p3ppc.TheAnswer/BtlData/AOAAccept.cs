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
    internal unsafe class AOAAccept
    {
        private Memory _memory;
        private IAsmHook _isTheAnswerSetHook;
        private CheckForDebuggerDelegate _checkForDebuggerHook;
        private BitCheckDelegate _bitCheckHook;
        private IReverseWrapper<IsTheAnswerSetDelegate> _isTheAnswerSetReverseWrapper;
        private IReverseWrapper<CheckForDebuggerDelegate> _checkForDebuggerWrapper;
        private IReverseWrapper<BitCheckDelegate> _bitCheckWrapper;

        [Function(CallingConventions.Microsoft)]
        private delegate long CheckForDebuggerDelegate(byte* param_1);

        [Function(CallingConventions.Microsoft)]
        private delegate long BitCheckDelegate(int bitId);

        private byte* debugValue;

        internal void Hook(IReloadedHooks hooks)
        {
            _memory = Memory.Instance;

            debugValue = (byte*)_memory.Allocate((sizeof(byte))).Address;

            *debugValue = 1;

            Utils.SigScan("48 89 4C 24 08 48 83 EC 38 48 8B 44 24 40 48 89 44 24 20 48 8B 44 24 40 0F B6 00 85 C0 74 18 83 3D A2 C8 20 03 00 74 0F FF 15 FA B0 19 00 39 05 94 C8 20 03 75 01 90 48 83 C4 38 C3", "CheckForDebugger", address =>
            {
                _checkForDebuggerHook = hooks.CreateWrapper<CheckForDebuggerDelegate>(address, out _);
            });

            Utils.SigScan("40 53 48 83 EC 20 8B D9 48 8D 0D ?? ?? ?? ?? E8 ?? ?? ?? ?? 8B C3 99 83 E2 1F 03 C2 8B C8 83 E0 1F 2B C2", "BitCheck", address =>
            {
                _bitCheckHook = hooks.CreateWrapper<BitCheckDelegate>(address, out _);
            });

            Utils.SigScan("48 8D 64 24 ?? 48 89 0C 24 48 C7 C1 ?? ?? ?? ?? 48 8D 89 ?? ?? ?? ?? 48 87 0C 24 9C 48 83 EC 08 48 89 04 24 53 BB ?? ?? ?? ?? B8 ?? ?? ?? ?? 52", "AOAAccept", address => //Rewrote the entire function due to denuvo
            {
                nuint debugValuePtr = (nuint)debugValue;
                string[] asm =
                {
                    "use64",
                    "push rbx",
                    "sub rsp, 0x20",
                    "mov rbx, rcx",
                    $"lea rcx, byte [{debugValuePtr}]",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(_checkForDebuggerHook, out _checkForDebuggerWrapper)}",
                    "mov rax, [rbx + 0x38]",
                    "cmp byte [rax + 0xA2], 0",
                    "jne defaultVoice",
                    "movzx ecx, word [rax + 0xA4]",
                    "sub ecx, 2",
                    "je yukariVoice",
                    "sub ecx, 1",
                    "je aigisVoice",
                    "sub ecx, 1",
                    "je mitsuruVoice",
                    "sub ecx, 1",
                    "je junpeiVoice",
                    "sub ecx, 2",
                    "je akihikoVoice",
                    "sub ecx, 1",
                    "je kenVoice",
                    "cmp ecx, 1",
                    "je shinjiVoice",
                    "label defaultVoice",
                    "mov eax, 0xFFFFFFFF",
                    "add rsp, 0x20",
                    "pop rbx",
                    $"{hooks.Utilities.GetAbsoluteJumpMnemonics(address + 108, true)}",
                    "label shinjiVoice",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(IsTheAnswerSet, out _isTheAnswerSetReverseWrapper)}",
                    $"cmp rax, {(int)Scenario.Answer}",
                    "je metisVoice",
                    "mov eax, 0x282",
                    "jmp loadSlot9Voice",
                    "label metisVoice",
                    "mov eax, 0x535",
                    "label loadSlot9Voice",
                    "add rsp, 0x20",
                    "pop rbx",
                    $"{hooks.Utilities.GetAbsoluteJumpMnemonics(address + 108, true)}",
                    "label kenVoice",
                    "mov eax, 0x233",
                    "add rsp, 0x20",
                    "pop rbx",
                    $"{hooks.Utilities.GetAbsoluteJumpMnemonics(address + 108, true)}",
                    "label akihikoVoice",
                    "mov eax, 0x20B",
                    "add rsp, 0x20",
                    "pop rbx",
                    $"{hooks.Utilities.GetAbsoluteJumpMnemonics(address + 108, true)}",
                    "label junpeiVoice",
                    "mov eax, 0x1AF",
                    "add rsp, 0x20",
                    "pop rbx",
                    $"{hooks.Utilities.GetAbsoluteJumpMnemonics(address + 108, true)}",
                    "label mitsuruVoice",
                    "mov eax, 0x166",
                    "add rsp, 0x20",
                    "pop rbx",
                    $"{hooks.Utilities.GetAbsoluteJumpMnemonics(address + 108, true)}",
                    "label aigisVoice",
                    "mov ecx, 0xDF",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(_bitCheckHook, out _bitCheckWrapper)}",
                    "test eax, eax",
                    "jne aigisEvolveVoice",
                    "mov eax, 0x104",
                    "jmp loadAigisVoice",
                    "label aigisEvolveVoice",
                    "mov eax, 0x103",
                    "label loadAigisVoice",
                    "add rsp, 0x20",
                    "pop rbx",
                    $"{hooks.Utilities.GetAbsoluteJumpMnemonics(address + 108, true)}",
                    "label yukariVoice",
                    "mov eax, 0xB0",
                    "add rsp, 0x20",
                    "pop rbx",
                    $"{hooks.Utilities.GetAbsoluteJumpMnemonics(address + 108, true)}"
                };
                _isTheAnswerSetHook = hooks.CreateAsmHook(asm, address, AsmHookBehaviour.DoNotExecuteOriginal).Activate();
            });
        }
        [Function(new[] { Register.rax, Register.r13 }, Register.rax, true)]
        private delegate Scenario IsTheAnswerSetDelegate();
    }
}