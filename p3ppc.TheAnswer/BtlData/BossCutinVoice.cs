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
    internal unsafe class BossCutinVoice
    {
        private Memory _memory;
        private IAsmHook _isTheAnswerSetHook;
        private IReverseWrapper<IsTheAnswerSetDelegate> _isTheAnswerSetReverseWrapper;

        internal void Hook(IReloadedHooks hooks)
        {
            _memory = Memory.Instance;

            Utils.SigScan("81 E9 ?? ?? ?? ?? 74 58 83 E9 03 74 43 83 E9 01 74 2E 83 E9 03 74 19 83 F9 01 0F 85 ?? ?? ?? ?? B8 ?? ?? ?? ?? 48 8B 5C 24 ?? 48 83 C4 20 5F", "BossCutinVoice", address =>
            {
                string[] asm =
                {
                    "use64",
                    "sub ecx, 0xE9",
                    "je metisBossVoice",
                    "sub ecx, 1",
                    "je shadowHeroVoice", //Uses a dummy file to prevent softlock for the cutin sfx mod
                    "sub ecx, 1",
                    "je akihikoBossVoice",
                    "sub ecx, 1",
                    "je kenBossVoice",
                    "sub ecx, 1",
                    "je junpeiBossVoice",
                    "sub ecx, 1",
                    "je koromaruBossVoice",
                    "sub ecx, 1",
                    "je yukariBossVoice",
                    "sub ecx, 1",
                    "je mitsuruBossVoice",
                    "sub ecx, 0xF",
                    "je shadowHeroFVoice", //Uses a dummy file to prevent softlock for the cutin sfx mod
                    "sub ecx, 9",
                    "je chidoriVoice",
                    "sub ecx, 3",
                    "je takayaVoice",
                    "sub ecx, 1",
                    "je jinVoice",
                    "sub ecx, 3",
                    "je jin2Voice",
                    "sub ecx, 1",
                    "je takaya2Voice",
                    "sub ecx, 0x16",
                    "je elizabethVoice",
                    "sub ecx, 4",
                    "je theoVoice",
                    "cmp ecx, 1",
                    "jne defaultVoice",
                    "mov eax, 0x597",
                    "mov rbx, [rsp + 0x30]",
                    "add rsp, 0x20",
                    "pop rdi",
                    $"{hooks.Utilities.GetAbsoluteJumpMnemonics(address + 111, true)}",
                    "label theoVoice",
                    "mov eax, 0x597",
                    "mov rbx, [rsp + 0x30]",
                    "add rsp, 0x20",
                    "pop rdi",
                    $"{hooks.Utilities.GetAbsoluteJumpMnemonics(address + 111, true)}",
                    "label elizabethVoice",
                    "mov eax, 0x597",
                    "mov rbx, [rsp + 0x30]",
                    "add rsp, 0x20",
                    "pop rdi",
                    $"{hooks.Utilities.GetAbsoluteJumpMnemonics(address + 111, true)}",
                    "label takaya2Voice",
                    "mov eax, 0x2F8",
                    "mov rbx, [rsp + 0x30]",
                    "add rsp, 0x20",
                    "pop rdi",
                    $"{hooks.Utilities.GetAbsoluteJumpMnemonics(address + 111, true)}",
                    "label jin2Voice",
                    "mov eax, 0x30C",
                    "mov rbx, [rsp + 0x30]",
                    "add rsp, 0x20",
                    "pop rdi",
                    $"{hooks.Utilities.GetAbsoluteJumpMnemonics(address + 111, true)}",
                    "label jinVoice",
                    "mov eax, 0x30B",
                    "mov rbx, [rsp + 0x30]",
                    "add rsp, 0x20",
                    "pop rdi",
                    $"{hooks.Utilities.GetAbsoluteJumpMnemonics(address + 111, true)}",
                    "label takayaVoice",
                    "mov eax, 0x2F7",
                    "mov rbx, [rsp + 0x30]",
                    "add rsp, 0x20",
                    "pop rdi",
                    $"{hooks.Utilities.GetAbsoluteJumpMnemonics(address + 111, true)}",
                    "label chidoriVoice",
                    "mov eax, 0x321",
                    "mov rbx, [rsp + 0x30]",
                    "add rsp, 0x20",
                    "pop rdi",
                    $"{hooks.Utilities.GetAbsoluteJumpMnemonics(address + 111, true)}",
                    "label shadowHeroFVoice",
                    "mov eax, 0x597",
                    "mov rbx, [rsp + 0x30]",
                    "add rsp, 0x20",
                    "pop rdi",
                    $"{hooks.Utilities.GetAbsoluteJumpMnemonics(address + 111, true)}",
                    "label mitsuruBossVoice",
                    "mov eax, 0x160",
                    "mov rbx, [rsp + 0x30]",
                    "add rsp, 0x20",
                    "pop rdi",
                    $"{hooks.Utilities.GetAbsoluteJumpMnemonics(address + 111, true)}",
                    "label yukariBossVoice",
                    "mov eax, 0xAA",
                    "mov rbx, [rsp + 0x30]",
                    "add rsp, 0x20",
                    "pop rdi",
                    $"{hooks.Utilities.GetAbsoluteJumpMnemonics(address + 111, true)}",
                    "label koromaruBossVoice",
                    "mov eax, 0x2C4",
                    "mov rbx, [rsp + 0x30]",
                    "add rsp, 0x20",
                    "pop rdi",
                    $"{hooks.Utilities.GetAbsoluteJumpMnemonics(address + 111, true)}",
                    "label junpeiBossVoice",
                    "mov eax, 0x1A9",
                    "mov rbx, [rsp + 0x30]",
                    "add rsp, 0x20",
                    "pop rdi",
                    $"{hooks.Utilities.GetAbsoluteJumpMnemonics(address + 111, true)}",
                    "label kenBossVoice",
                    "mov eax, 0x23B",
                    "mov rbx, [rsp + 0x30]",
                    "add rsp, 0x20",
                    "pop rdi",
                    $"{hooks.Utilities.GetAbsoluteJumpMnemonics(address + 111, true)}",
                    "label akihikoBossVoice",
                    "mov eax, 0x1F2",
                    "mov rbx, [rsp + 0x30]",
                    "add rsp, 0x20",
                    "pop rdi",
                    $"{hooks.Utilities.GetAbsoluteJumpMnemonics(address + 111, true)}",
                    "label shadowHeroVoice",
                    "mov eax, 0x597",
                    "mov rbx, [rsp + 0x30]",
                    "add rsp, 0x20",
                    "pop rdi",
                    $"{hooks.Utilities.GetAbsoluteJumpMnemonics(address + 111, true)}",
                    "label metisBossVoice",
                    "mov eax, 0x530",
                    "mov rbx, [rsp + 0x30]",
                    "add rsp, 0x20",
                    "pop rdi",
                    $"{hooks.Utilities.GetAbsoluteJumpMnemonics(address + 111, true)}",
                    "label defaultVoice",
                    $"{hooks.Utilities.GetAbsoluteJumpMnemonics(address + 1556, true)}"
                };
                _isTheAnswerSetHook = hooks.CreateAsmHook(asm, address, AsmHookBehaviour.DoNotExecuteOriginal).Activate();
            });
        }
        [Function(new[] { Register.rax, Register.r13 }, Register.rax, true)]
        private delegate Scenario IsTheAnswerSetDelegate();
    }
}