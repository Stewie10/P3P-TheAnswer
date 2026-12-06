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
    internal unsafe class MetisOrgiaMode
    {
        private Memory _memory;
        private IAsmHook _isTheAnswerSetHook;
        private SomeBoolFunctionDelegate _someBoolFunctionHook;
        private SoundCreatorDelegate _soundCreatorHook;
        private IReverseWrapper<IsTheAnswerSetDelegate> _isTheAnswerSetReverseWrapper;
        private IReverseWrapper<SomeBoolFunctionDelegate> _someBoolFunctionWrapper;
        private IReverseWrapper<SoundCreatorDelegate> _soundCreatorWrapper;

        [Function(CallingConventions.Microsoft)]
        private delegate bool SomeBoolFunctionDelegate(long param_1, int param_2);

        [Function(CallingConventions.Microsoft)]
        private delegate long SoundCreatorDelegate(ushort type, short effectID, ushort majorID, ushort minorID);

        private long* someValue;

        internal void Hook(IReloadedHooks hooks)
        {
            _memory = Memory.Instance;

            someValue = (long*)_memory.Allocate((sizeof(long))).Address;

            *someValue = 0x611ACD42;

            Utils.SigScan("48 89 5C 24 08 57 48 83 EC 20 48 89 CB 89 D7 48 8D 0D D3 10 C6 FB E8 BD 8D A0 F8 85 7B 0C B8 00 00 00 00 48 8B 5C 24 30 0F 95 D0 48 83 C4 20 5F C3", "SomeBoolFunction", address =>
            {
                _someBoolFunctionHook = hooks.CreateWrapper<SomeBoolFunctionDelegate>(address, out _);
            });

            Utils.SigScan("48 89 5C 24 ?? 48 89 6C 24 ?? 48 89 74 24 ?? 57 48 83 EC 20 0F B7 F9 0F BF DA 48 8D 0D ?? ?? ?? ?? 41 0F B7 F1 41 0F B7 E8 E8 ?? ?? ?? ?? 89 DA 44 0F B7 CE 44 0F B7 C5 0F B7 CF 48 8B 5C 24 ?? 48 8B 6C 24 ?? 48 8B 74 24 ?? 48 83 C4 20 5F E9 ?? ?? ?? ??", "SoundCreator", address =>
            {
                _soundCreatorHook = hooks.CreateWrapper<SoundCreatorDelegate>(address, out _);
            });

            Utils.SigScan("0F B7 81 ?? ?? ?? ?? 66 39 E8 40 0F 94 D6 66 8B 15 ?? ?? ?? ?? 66 81 F2 ?? ?? 66 01 D6 66 39 E8 75 6A 48 8B 89 ?? ?? ?? ?? BA ?? ?? ?? ??", "MetisOrgiaMode", address =>
            {
                nuint someValuePtr = (nuint)someValue;
                string[] asm =
                {
                    "use64",
                    "mov r13, rcx",
                    "mov r15, rdx",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(IsTheAnswerSet, out _isTheAnswerSetReverseWrapper)}",
                    $"cmp rax, {(int)Scenario.Answer}",
                    "je getSlot9OrgiaMode",
                    "mov rcx, r13",
                    "mov rdx, r15",
                    "movzx eax, word [rcx + 0xA4]",
                    "cmp ax, bp",
                    "sete sil",
                    "mov dx, 6",
                    "add si, dx",
                    "cmp ax, bp",
                    "mov r13, 0",
                    "mov r15, 0",
                    $"{hooks.Utilities.GetAbsoluteJumpMnemonics(address + 32, true)}",
                    "label getSlot9OrgiaMode",
                    "mov rcx, r13",
                    "mov rdx, r15",
                    "movzx eax, word [rcx + 0xA4]",
                    "cmp ax, 9",
                    "sete sil",
                    "mov dx, 6",
                    "add si, dx",
                    "cmp ax, 9",
                    "mov r13, 0",
                    "mov r15, 0",
                    $"{hooks.Utilities.GetAbsoluteJumpMnemonics(address + 32, true)}"
                };
                _isTheAnswerSetHook = hooks.CreateAsmHook(asm, address, AsmHookBehaviour.DoNotExecuteOriginal).Activate();
            });
        }
        [Function(new[] { Register.rax, Register.r13 }, Register.rax, true)]
        private delegate Scenario IsTheAnswerSetDelegate();
    }
}