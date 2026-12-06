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
    internal unsafe class MetisVoiceClips
    {
        private Memory _memory;
        private IAsmHook _isTheAnswerSetHook;
        private GetRandomNumberDelegate _getRandomNumberHook;
        private BitCheckDelegate _bitCheckHook;
        private BitToggleDelegate _bitToggleHook;
        private IReverseWrapper<IsTheAnswerSetDelegate> _isTheAnswerSetReverseWrapper;
        private IReverseWrapper<GetRandomNumberDelegate> _getRandomNumberWrapper;
        private IReverseWrapper<BitCheckDelegate> _bitCheckWrapper;
        private IReverseWrapper<BitToggleDelegate> _bitToggleWrapper;

        [Function(CallingConventions.Microsoft)]
        private delegate long GetRandomNumberDelegate(uint rndNumber);

        [Function(CallingConventions.Microsoft)]
        private delegate long BitCheckDelegate(int bitId);

        [Function(CallingConventions.Microsoft)]
        private delegate long BitToggleDelegate(int bitId, int isEnabled);

        internal void Hook(IReloadedHooks hooks)
        {
            _memory = Memory.Instance;

            Utils.SigScan("48 89 5C 24 ?? 57 48 83 EC 20 89 CB 48 8D 0D ?? ?? ?? ?? E8 ?? ?? ?? ?? 85 DB 75 15 8B 15 ?? ?? ?? ?? 48 8D 0D ?? ?? ?? ?? 83 C2 04 E8 ?? ?? ?? ??", "GetRandomNumber", address =>
            {
                _getRandomNumberHook = hooks.CreateWrapper<GetRandomNumberDelegate>(address, out _);
            });

            Utils.SigScan("40 53 48 83 EC 20 8B D9 48 8D 0D ?? ?? ?? ?? E8 ?? ?? ?? ?? 8B C3 99 83 E2 1F 03 C2 8B C8 83 E0 1F 2B C2", "BitCheck", address =>
            {
                _bitCheckHook = hooks.CreateWrapper<BitCheckDelegate>(address, out _);
            });

            Utils.SigScan("48 89 5C 24 ?? 57 48 83 EC 20 89 CB 89 D7 48 8D 0D ?? ?? ?? ?? E8 ?? ?? ?? ?? 81 FB ?? ?? ?? ?? 76 15 8B 15 ?? ?? ?? ?? 48 8D 0D ?? ?? ?? ?? 83 C2 03 E8 ?? ?? ?? ??", "BitToggle", address =>
            {
                _bitToggleHook = hooks.CreateWrapper<BitToggleDelegate>(address, out _);
            });

            Utils.SigScan("8B 05 ?? ?? ?? ?? 35 ?? ?? ?? ?? 48 83 C4 20 5B C3 B8 C8 02 00 00", "AOAPrompt", address =>
            {
                string[] asm =
                {
                    "use64",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(IsTheAnswerSet, out _isTheAnswerSetReverseWrapper)}",
                    $"cmp rax, {(int)Scenario.Answer}",
                    "je metisVoice",
                    "mov eax, 0x280",
                    "jmp loadSlot9Voice",
                    "label metisVoice",
                    "mov eax, 0x533",
                    "label loadSlot9Voice",
                    "add rsp, 0x20",
                    "pop rbx",
                    $"{hooks.Utilities.GetAbsoluteJumpMnemonics(address + 16, true)}"
                };
                _isTheAnswerSetHook = hooks.CreateAsmHook(asm, address, AsmHookBehaviour.DoNotExecuteOriginal).Activate();
            });

            Utils.SigScan("B8 ?? ?? ?? ?? 48 83 C4 20 5B C3 B8 C9 02 00 00", "AOACancel", address =>
            {
                string[] asm =
                {
                    "use64",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(IsTheAnswerSet, out _isTheAnswerSetReverseWrapper)}",
                    $"cmp rax, {(int)Scenario.Answer}",
                    "je metisVoice",
                    "mov eax, 0x281",
                    "jmp loadSlot9Voice",
                    "label metisVoice",
                    "mov eax, 0x534",
                    "label loadSlot9Voice",
                    "add rsp, 0x20",
                    "pop rbx",
                    $"{hooks.Utilities.GetAbsoluteJumpMnemonics(address + 10, true)}"
                };
                _isTheAnswerSetHook = hooks.CreateAsmHook(asm, address, AsmHookBehaviour.DoNotExecuteOriginal).Activate();
            });

            Utils.SigScan("B8 76 02 00 00 48 8B 5C 24 ?? 48 83 C4 20 5E C3 8B 0D ?? ?? ?? ?? 83 F9 FF", "BtlFinishHP100", address =>
            {
                string[] asm =
                {
                    "use64",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(IsTheAnswerSet, out _isTheAnswerSetReverseWrapper)}",
                    $"cmp rax, {(int)Scenario.Answer}",
                    "je metisVoice",
                    "mov eax, 0x276",
                    "jmp loadSlot9Voice",
                    "label metisVoice",
                    "mov eax, 0x52A",
                    "label loadSlot9Voice",
                    "mov rbx, [rsp + 0x38]",
                    "add rsp, 0x20",
                    "pop rsi",
                    $"{hooks.Utilities.GetAbsoluteJumpMnemonics(address + 15, true)}"
                };
                _isTheAnswerSetHook = hooks.CreateAsmHook(asm, address, AsmHookBehaviour.DoNotExecuteOriginal).Activate();
            });

            Utils.SigScan("B8 77 02 00 00 48 8B 5C 24 ?? 48 83 C4 20 5E C3 8B 0D ?? ?? ?? ?? 83 F9 FF", "BtlFinishHP70", address =>
            {
                string[] asm =
                {
                    "use64",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(IsTheAnswerSet, out _isTheAnswerSetReverseWrapper)}",
                    $"cmp rax, {(int)Scenario.Answer}",
                    "je metisVoice",
                    "mov eax, 0x277",
                    "jmp loadSlot9Voice",
                    "label metisVoice",
                    "mov eax, 0x52B",
                    "label loadSlot9Voice",
                    "mov rbx, [rsp + 0x38]",
                    "add rsp, 0x20",
                    "pop rsi",
                    $"{hooks.Utilities.GetAbsoluteJumpMnemonics(address + 15, true)}"
                };
                _isTheAnswerSetHook = hooks.CreateAsmHook(asm, address, AsmHookBehaviour.DoNotExecuteOriginal).Activate();
            });

            Utils.SigScan("B8 78 02 00 00 48 8B 5C 24 ?? 48 83 C4 20 5E C3 8B 0D ?? ?? ?? ?? 83 F9 FF", "BtlFinishHP30", address =>
            {
                string[] asm =
                {
                    "use64",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(IsTheAnswerSet, out _isTheAnswerSetReverseWrapper)}",
                    $"cmp rax, {(int)Scenario.Answer}",
                    "je metisVoice",
                    "mov eax, 0x278",
                    "jmp loadSlot9Voice",
                    "label metisVoice",
                    "mov eax, 0x52C",
                    "label loadSlot9Voice",
                    "mov rbx, [rsp + 0x38]",
                    "add rsp, 0x20",
                    "pop rsi",
                    $"{hooks.Utilities.GetAbsoluteJumpMnemonics(address + 15, true)}"
                };
                _isTheAnswerSetHook = hooks.CreateAsmHook(asm, address, AsmHookBehaviour.DoNotExecuteOriginal).Activate();
            });

            Utils.SigScan("8D 83 83 02 00 00 E9 ?? ?? ?? ?? 0F B7 82 ?? ?? ?? ?? 83 C0 FE", "OneMoreAigis", address =>
            {
                string[] asm =
                {
                    "use64",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(IsTheAnswerSet, out _isTheAnswerSetReverseWrapper)}",
                    $"cmp rax, {(int)Scenario.Answer}",
                    "je metisVoice",
                    "lea eax, [rbx + 0x283]",
                    "jmp loadSlot9Voice",
                    "label metisVoice",
                    "lea eax, [rbx + 0x544]",
                    "label loadSlot9Voice",
                    $"{hooks.Utilities.GetAbsoluteJumpMnemonics(address + 1782, true)}"
                };
                _isTheAnswerSetHook = hooks.CreateAsmHook(asm, address, AsmHookBehaviour.DoNotExecuteOriginal).Activate();
            });

            Utils.SigScan("8D 83 85 02 00 00 E9 ?? ?? ?? ?? 0F B7 82 ?? ?? ?? ?? 83 C0 FE", "OneMoreYukari", address =>
            {
                string[] asm =
                {
                    "use64",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(IsTheAnswerSet, out _isTheAnswerSetReverseWrapper)}",
                    $"cmp rax, {(int)Scenario.Answer}",
                    "je metisVoice",
                    "lea eax, [rbx + 0x285]",
                    "jmp loadSlot9Voice",
                    "label metisVoice",
                    "lea eax, [rbx + 0x542]",
                    "label loadSlot9Voice",
                    $"{hooks.Utilities.GetAbsoluteJumpMnemonics(address + 1559, true)}"
                };
                _isTheAnswerSetHook = hooks.CreateAsmHook(asm, address, AsmHookBehaviour.DoNotExecuteOriginal).Activate();
            });

            Utils.SigScan("8D 83 89 02 00 00 E9 ?? ?? ?? ?? 0F B7 82 ?? ?? ?? ?? 83 C0 FE", "OneMoreMitsuru", address =>
            {
                string[] asm =
                {
                    "use64",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(IsTheAnswerSet, out _isTheAnswerSetReverseWrapper)}",
                    $"cmp rax, {(int)Scenario.Answer}",
                    "je metisVoice",
                    "lea eax, [rbx + 0x289]",
                    "jmp loadSlot9Voice",
                    "label metisVoice",
                    "lea eax, [rbx + 0x546]",
                    "label loadSlot9Voice",
                    $"{hooks.Utilities.GetAbsoluteJumpMnemonics(address + 1113, true)}"
                };
                _isTheAnswerSetHook = hooks.CreateAsmHook(asm, address, AsmHookBehaviour.DoNotExecuteOriginal).Activate();
            });

            Utils.SigScan("8D 83 8B 02 00 00 E9 ?? ?? ?? ?? 0F B7 82 ?? ?? ?? ?? 83 C0 FE", "OneMoreJunpei", address =>
            {
                string[] asm =
                {
                    "use64",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(IsTheAnswerSet, out _isTheAnswerSetReverseWrapper)}",
                    $"cmp rax, {(int)Scenario.Answer}",
                    "je metisVoice",
                    "lea eax, [rbx + 0x28B]",
                    "jmp loadSlot9Voice",
                    "label metisVoice",
                    "lea eax, [rbx + 0x548]",
                    "label loadSlot9Voice",
                    $"{hooks.Utilities.GetAbsoluteJumpMnemonics(address + 890, true)}"
                };
                _isTheAnswerSetHook = hooks.CreateAsmHook(asm, address, AsmHookBehaviour.DoNotExecuteOriginal).Activate();
            });

            Utils.SigScan("8D 83 8D 02 00 00 E9 ?? ?? ?? ?? 0F B7 82 ?? ?? ?? ?? 83 C0 FE", "OneMoreAkihiko", address =>
            {
                string[] asm =
                {
                    "use64",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(IsTheAnswerSet, out _isTheAnswerSetReverseWrapper)}",
                    $"cmp rax, {(int)Scenario.Answer}",
                    "je metisVoice",
                    "lea eax, [rbx + 0x28D]",
                    "jmp loadSlot9Voice",
                    "label metisVoice",
                    "lea eax, [rbx + 0x54A]",
                    "label loadSlot9Voice",
                    $"{hooks.Utilities.GetAbsoluteJumpMnemonics(address + 667, true)}"
                };
                _isTheAnswerSetHook = hooks.CreateAsmHook(asm, address, AsmHookBehaviour.DoNotExecuteOriginal).Activate();
            });

            Utils.SigScan("8D 83 8F 02 00 00 E9 ?? ?? ?? ?? 0F B7 82 ?? ?? ?? ?? 83 C0 FE", "OneMoreKen", address =>
            {
                string[] asm =
                {
                    "use64",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(IsTheAnswerSet, out _isTheAnswerSetReverseWrapper)}",
                    $"cmp rax, {(int)Scenario.Answer}",
                    "je metisVoice",
                    "lea eax, [rbx + 0x28F]",
                    "jmp loadSlot9Voice",
                    "label metisVoice",
                    "lea eax, [rbx + 0x54C]",
                    "label loadSlot9Voice",
                    $"{hooks.Utilities.GetAbsoluteJumpMnemonics(address + 444, true)}"
                };
                _isTheAnswerSetHook = hooks.CreateAsmHook(asm, address, AsmHookBehaviour.DoNotExecuteOriginal).Activate();
            });

            Utils.SigScan("B9 ?? ?? ?? ?? E8 ?? ?? ?? ?? 83 F8 32 0F 92 C3 8D 83 BF 00 00 00 E9 ?? ?? ?? ??", "OneMoreShinjiMetisYukari", address =>
            {
                string[] asm =
                {
                    "use64",
                    "mov ecx, 0x64",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(_getRandomNumberHook, out _getRandomNumberWrapper)}",
                    "cmp eax, 0x32",
                    "setb bl",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(IsTheAnswerSet, out _isTheAnswerSetReverseWrapper)}",
                    $"cmp rax, {(int)Scenario.Answer}",
                    "je yukariVoiceMetis",
                    "lea eax, [rbx + 0xBF]",
                    "jmp loadYukariVoice",
                    "label yukariVoiceMetis",
                    "lea eax, [rbx + 0xC3]",
                    "label loadYukariVoice",
                    $"{hooks.Utilities.GetAbsoluteJumpMnemonics(address + 399, true)}"
                };
                _isTheAnswerSetHook = hooks.CreateAsmHook(asm, address, AsmHookBehaviour.DoNotExecuteOriginal).Activate();
            });

            Utils.SigScan("B9 ?? ?? ?? ?? E8 ?? ?? ?? ?? 83 F8 32 0F 92 C3 8D 83 75 01 00 00 E9 ?? ?? ?? ??", "OneMoreShinjiMetisMitsuru", address =>
            {
                string[] asm =
                {
                    "use64",
                    "mov ecx, 0x64",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(_getRandomNumberHook, out _getRandomNumberWrapper)}",
                    "cmp eax, 0x32",
                    "setb bl",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(IsTheAnswerSet, out _isTheAnswerSetReverseWrapper)}",
                    $"cmp rax, {(int)Scenario.Answer}",
                    "je mitsuruVoiceMetis",
                    "lea eax, [rbx + 0x175]",
                    "jmp loadMitsuruVoice",
                    "label mitsuruVoiceMetis",
                    "lea eax, [rbx + 0x179]",
                    "label loadMitsuruVoice",
                    $"{hooks.Utilities.GetAbsoluteJumpMnemonics(address + 345, true)}"
                };
                _isTheAnswerSetHook = hooks.CreateAsmHook(asm, address, AsmHookBehaviour.DoNotExecuteOriginal).Activate();
            });

            Utils.SigScan("B9 ?? ?? ?? ?? E8 ?? ?? ?? ?? 83 F8 32 0F 92 C3 8D 83 BE 01 00 00 E9 ?? ?? ?? ??", "OneMoreShinjiMetisJunpei", address =>
            {
                string[] asm =
                {
                    "use64",
                    "mov ecx, 0x64",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(_getRandomNumberHook, out _getRandomNumberWrapper)}",
                    "cmp eax, 0x32",
                    "setb bl",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(IsTheAnswerSet, out _isTheAnswerSetReverseWrapper)}",
                    $"cmp rax, {(int)Scenario.Answer}",
                    "je junpeiVoiceMetis",
                    "lea eax, [rbx + 0x1BE]",
                    "jmp loadJunpeiVoice",
                    "label junpeiVoiceMetis",
                    "lea eax, [rbx + 0x1C2]",
                    "label loadJunpeiVoice",
                    $"{hooks.Utilities.GetAbsoluteJumpMnemonics(address + 318, true)}"
                };
                _isTheAnswerSetHook = hooks.CreateAsmHook(asm, address, AsmHookBehaviour.DoNotExecuteOriginal).Activate();
            });

            Utils.SigScan("B9 ?? ?? ?? ?? E8 ?? ?? ?? ?? 83 F8 32 0F 92 C3 8D 83 07 02 00 00 E9 ?? ?? ?? ??", "OneMoreShinjiMetisAkihiko", address =>
            {
                string[] asm =
                {
                    "use64",
                    "mov ecx, 0x64",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(_getRandomNumberHook, out _getRandomNumberWrapper)}",
                    "cmp eax, 0x32",
                    "setb bl",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(IsTheAnswerSet, out _isTheAnswerSetReverseWrapper)}",
                    $"cmp rax, {(int)Scenario.Answer}",
                    "je akihikoVoiceMetis",
                    "lea eax, [rbx + 0x207]",
                    "jmp loadAkihikoVoice",
                    "label akihikoVoiceMetis",
                    "lea eax, [rbx + 0x20B]",
                    "label loadAkihikoVoice",
                    $"{hooks.Utilities.GetAbsoluteJumpMnemonics(address + 291, true)}"
                };
                _isTheAnswerSetHook = hooks.CreateAsmHook(asm, address, AsmHookBehaviour.DoNotExecuteOriginal).Activate();
            });

            Utils.SigScan("B9 ?? ?? ?? ?? E8 ?? ?? ?? ?? 83 F8 32 0F 92 C3 8D 83 50 02 00 00 E9 ?? ?? ?? ??", "OneMoreShinjiMetisKen", address =>
            {
                string[] asm =
                {
                    "use64",
                    "mov ecx, 0x64",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(_getRandomNumberHook, out _getRandomNumberWrapper)}",
                    "cmp eax, 0x32",
                    "setb bl",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(IsTheAnswerSet, out _isTheAnswerSetReverseWrapper)}",
                    $"cmp rax, {(int)Scenario.Answer}",
                    "je kenVoiceMetis",
                    "lea eax, [rbx + 0x250]",
                    "jmp loadKenVoice",
                    "label kenVoiceMetis",
                    "lea eax, [rbx + 0x254]",
                    "label loadKenVoice",
                    $"{hooks.Utilities.GetAbsoluteJumpMnemonics(address + 264, true)}"
                };
                _isTheAnswerSetHook = hooks.CreateAsmHook(asm, address, AsmHookBehaviour.DoNotExecuteOriginal).Activate();
            });

            Utils.SigScan("B9 ?? ?? ?? ?? E8 ?? ?? ?? ?? 83 F8 32 0F 92 C3 8D 83 91 02 00 00 E9 ?? ?? ?? ??", "OneMoreShinjiMetisSlot9", address =>
            {
                string[] asm =
                {
                    "use64",
                    "mov ecx, 0x64",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(_getRandomNumberHook, out _getRandomNumberWrapper)}",
                    "cmp eax, 0x32",
                    "setb bl",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(IsTheAnswerSet, out _isTheAnswerSetReverseWrapper)}",
                    $"cmp rax, {(int)Scenario.Answer}",
                    "je metisVoice",
                    "lea eax, [rbx + 0x291]",
                    "jmp loadSlot9Voice",
                    "label metisVoice",
                    "lea eax, [rbx + 0x542]",
                    "label loadSlot9Voice",
                    $"{hooks.Utilities.GetAbsoluteJumpMnemonics(address + 237, true)}"
                };
                _isTheAnswerSetHook = hooks.CreateAsmHook(asm, address, AsmHookBehaviour.DoNotExecuteOriginal).Activate();
            });

            Utils.SigScan("8D 83 93 02 00 00 EB 05 B8 ?? ?? ?? ?? 4C 8D 9C 24 ?? ?? ?? ??", "OneMoreKoromaru", address =>
            {
                string[] asm =
                {
                    "use64",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(IsTheAnswerSet, out _isTheAnswerSetReverseWrapper)}",
                    $"cmp rax, {(int)Scenario.Answer}",
                    "je metisVoice",
                    "lea eax, [rbx + 0x293]",
                    "jmp loadSlot9Voice",
                    "label metisVoice",
                    "lea eax, [rbx + 0x54E]",
                    "label loadSlot9Voice",
                    $"{hooks.Utilities.GetAbsoluteJumpMnemonics(address + 13, true)}"
                };
                _isTheAnswerSetHook = hooks.CreateAsmHook(asm, address, AsmHookBehaviour.DoNotExecuteOriginal).Activate();
            });

            Utils.SigScan("B9 5D 13 00 00 E8 ?? ?? ?? ?? 85 C0 75 1D 8D 50 01 B9 ?? ?? ?? ?? E8 ?? ?? ?? ?? B8 ?? ?? ?? ?? 48 8B 5C 24 ?? 48 83 C4 20 5F C3", "CutinVoice", address =>
            {
                string[] asm =
                {
                    "use64",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(IsTheAnswerSet, out _isTheAnswerSetReverseWrapper)}",
                    $"cmp rax, {(int)Scenario.Answer}",
                    "je metisVoice",
                    "mov ecx, 0x135D",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(_bitCheckHook, out _bitCheckWrapper)}",
                    "test eax, eax",
                    "jne shinjiCutinVoiceRnd",
                    "lea edx, [rax + 1]",
                    "mov ecx, 0x135D",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(_bitToggleHook, out _bitToggleWrapper)}",
                    "mov eax, 0x27C",
                    "mov rbx, [rsp + 0x30]",
                    "add rsp, 0x20",
                    "pop rdi",
                    $"{hooks.Utilities.GetAbsoluteJumpMnemonics(address + 42, true)}",
                    "label shinjiCutinVoiceRnd",
                    "mov ecx, 0x64",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(_getRandomNumberHook, out _getRandomNumberWrapper)}",
                    "cmp eax, 0x32",
                    "jb shinjiVoice2",
                    "mov ecx, 0xFFFFFFFF",
                    "cmp ecx, 0xFFFFFFFF",
                    "je shinjiVoice1",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(_bitCheckHook, out _bitCheckWrapper)}",
                    "label shinjiVoice1",
                    "mov eax, 0x27B",
                    "mov rbx, [rsp + 0x30]",
                    "add rsp, 0x20",
                    "pop rdi",
                    $"{hooks.Utilities.GetAbsoluteJumpMnemonics(address + 89, true)}",
                    "label shinjiVoice2",
                    "mov eax, 0x27D",
                    "mov rbx, [rsp + 0x30]",
                    "add rsp, 0x20",
                    "pop rdi",
                    $"{hooks.Utilities.GetAbsoluteJumpMnemonics(address + 105, true)}",
                    "label metisVoice",
                    "mov ecx, 0x135D",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(_bitCheckHook, out _bitCheckWrapper)}",
                    "test eax, eax",
                    "jne metisCutinVoiceRnd",
                    "lea edx, [rax + 1]",
                    "mov ecx, 0x135D",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(_bitToggleHook, out _bitToggleWrapper)}",
                    "mov eax, 0x52F",
                    "mov rbx, [rsp + 0x30]",
                    "add rsp, 0x20",
                    "pop rdi",
                    $"{hooks.Utilities.GetAbsoluteJumpMnemonics(address + 42, true)}",
                    "label metisCutinVoiceRnd",
                    "mov ecx, 0x64",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(_getRandomNumberHook, out _getRandomNumberWrapper)}",
                    "cmp eax, 0x32",
                    "jb metisVoice2",
                    "mov ecx, 0xFFFFFFFF",
                    "cmp ecx, 0xFFFFFFFF",
                    "je metisVoice1",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(_bitCheckHook, out _bitCheckWrapper)}",
                    "label metisVoice1",
                    "mov eax, 0x52E",
                    "mov rbx, [rsp + 0x30]",
                    "add rsp, 0x20",
                    "pop rdi",
                    $"{hooks.Utilities.GetAbsoluteJumpMnemonics(address + 89, true)}",
                    "label metisVoice2",
                    "mov eax, 0x530",
                    "mov rbx, [rsp + 0x30]",
                    "add rsp, 0x20",
                    "pop rdi",
                    $"{hooks.Utilities.GetAbsoluteJumpMnemonics(address + 105, true)}"
                };
                _isTheAnswerSetHook = hooks.CreateAsmHook(asm, address, AsmHookBehaviour.DoNotExecuteOriginal).Activate();
            });

            Utils.SigScan("B9 ?? ?? ?? ?? E8 ?? ?? ?? ?? 33 C9 83 F8 32 0F 92 C1 8D 81 A7 02 00 00 48 83 C4 20 5B", "UndefeatedEnemy", address =>
            {
                string[] asm =
                {
                    "use64",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(IsTheAnswerSet, out _isTheAnswerSetReverseWrapper)}",
                    $"cmp rax, {(int)Scenario.Answer}",
                    "je metisVoice",
                    "mov ecx, 0x64",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(_getRandomNumberHook, out _getRandomNumberWrapper)}",
                    "xor ecx, ecx",
                    "cmp eax, 0x32",
                    "setb bl",
                    "lea eax, [rcx + 0x2A7]",
                    "add rsp, 0x20",
                    "pop rbx",
                    $"{hooks.Utilities.GetAbsoluteJumpMnemonics(address + 29, true)}",
                    "label metisVoice",
                    "mov ecx, 0x64",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(_getRandomNumberHook, out _getRandomNumberWrapper)}",
                    "xor ecx, ecx",
                    "cmp eax, 0x32",
                    "setb bl",
                    "lea eax, [rcx + 0x562]",
                    "add rsp, 0x20",
                    "pop rbx",
                    $"{hooks.Utilities.GetAbsoluteJumpMnemonics(address + 29, true)}"
                };
                _isTheAnswerSetHook = hooks.CreateAsmHook(asm, address, AsmHookBehaviour.DoNotExecuteOriginal).Activate();
            });

            Utils.SigScan("B8 9D 02 00 00 48 8B 5C 24 ?? 48 83 C4 20 5F C3 0F B7 81 ?? ?? ?? ?? 83 C0 FE", "AffinitySlash", address =>
            {
                string[] asm =
                {
                    "use64",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(IsTheAnswerSet, out _isTheAnswerSetReverseWrapper)}",
                    $"cmp rax, {(int)Scenario.Answer}",
                    "je metisVoice",
                    "mov eax, 0x29D",
                    "jmp loadSlot9Voice",
                    "label metisVoice",
                    "mov eax, 0x558",
                    "label loadSlot9Voice",
                    "mov rbx, [rsp + 0x30]",
                    "add rsp, 0x20",
                    "pop rdi",
                    $"{hooks.Utilities.GetAbsoluteJumpMnemonics(address + 15, true)}"
                };
                _isTheAnswerSetHook = hooks.CreateAsmHook(asm, address, AsmHookBehaviour.DoNotExecuteOriginal).Activate();
            });

            Utils.SigScan("B8 9E 02 00 00 48 8B 5C 24 ?? 48 83 C4 20 5F C3 0F B7 81 ?? ?? ?? ?? 83 C0 FE", "AffinityStrike", address =>
            {
                string[] asm =
                {
                    "use64",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(IsTheAnswerSet, out _isTheAnswerSetReverseWrapper)}",
                    $"cmp rax, {(int)Scenario.Answer}",
                    "je metisVoice",
                    "mov eax, 0x29E",
                    "jmp loadSlot9Voice",
                    "label metisVoice",
                    "mov eax, 0x559",
                    "label loadSlot9Voice",
                    "mov rbx, [rsp + 0x30]",
                    "add rsp, 0x20",
                    "pop rdi",
                    $"{hooks.Utilities.GetAbsoluteJumpMnemonics(address + 15, true)}"
                };
                _isTheAnswerSetHook = hooks.CreateAsmHook(asm, address, AsmHookBehaviour.DoNotExecuteOriginal).Activate();
            });

            Utils.SigScan("B8 9F 02 00 00 48 8B 5C 24 ?? 48 83 C4 20 5F C3 0F B7 81 ?? ?? ?? ?? 83 C0 FE", "AffinityPierce", address =>
            {
                string[] asm =
                {
                    "use64",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(IsTheAnswerSet, out _isTheAnswerSetReverseWrapper)}",
                    $"cmp rax, {(int)Scenario.Answer}",
                    "je metisVoice",
                    "mov eax, 0x29F",
                    "jmp loadSlot9Voice",
                    "label metisVoice",
                    "mov eax, 0x55A",
                    "label loadSlot9Voice",
                    "mov rbx, [rsp + 0x30]",
                    "add rsp, 0x20",
                    "pop rdi",
                    $"{hooks.Utilities.GetAbsoluteJumpMnemonics(address + 15, true)}"
                };
                _isTheAnswerSetHook = hooks.CreateAsmHook(asm, address, AsmHookBehaviour.DoNotExecuteOriginal).Activate();
            });

            Utils.SigScan("B8 A0 02 00 00 48 8B 5C 24 ?? 48 83 C4 20 5F C3 0F B7 81 ?? ?? ?? ?? 83 C0 FE", "AffinityFire", address =>
            {
                string[] asm =
                {
                    "use64",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(IsTheAnswerSet, out _isTheAnswerSetReverseWrapper)}",
                    $"cmp rax, {(int)Scenario.Answer}",
                    "je metisVoice",
                    "mov eax, 0x2A0",
                    "jmp loadSlot9Voice",
                    "label metisVoice",
                    "mov eax, 0x55B",
                    "label loadSlot9Voice",
                    "mov rbx, [rsp + 0x30]",
                    "add rsp, 0x20",
                    "pop rdi",
                    $"{hooks.Utilities.GetAbsoluteJumpMnemonics(address + 15, true)}"
                };
                _isTheAnswerSetHook = hooks.CreateAsmHook(asm, address, AsmHookBehaviour.DoNotExecuteOriginal).Activate();
            });

            Utils.SigScan("B8 A1 02 00 00 48 8B 5C 24 ?? 48 83 C4 20 5F C3 0F B7 81 ?? ?? ?? ?? 83 C0 FE", "AffinityIce", address =>
            {
                string[] asm =
                {
                    "use64",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(IsTheAnswerSet, out _isTheAnswerSetReverseWrapper)}",
                    $"cmp rax, {(int)Scenario.Answer}",
                    "je metisVoice",
                    "mov eax, 0x2A1",
                    "jmp loadSlot9Voice",
                    "label metisVoice",
                    "mov eax, 0x55C",
                    "label loadSlot9Voice",
                    "mov rbx, [rsp + 0x30]",
                    "add rsp, 0x20",
                    "pop rdi",
                    $"{hooks.Utilities.GetAbsoluteJumpMnemonics(address + 15, true)}"
                };
                _isTheAnswerSetHook = hooks.CreateAsmHook(asm, address, AsmHookBehaviour.DoNotExecuteOriginal).Activate();
            });

            Utils.SigScan("B8 A3 02 00 00 48 8B 5C 24 ?? 48 83 C4 20 5F C3 0F B7 81 ?? ?? ?? ?? 83 C0 FE", "AffinityElec", address =>
            {
                string[] asm =
                {
                    "use64",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(IsTheAnswerSet, out _isTheAnswerSetReverseWrapper)}",
                    $"cmp rax, {(int)Scenario.Answer}",
                    "je metisVoice",
                    "mov eax, 0x2A3",
                    "jmp loadSlot9Voice",
                    "label metisVoice",
                    "mov eax, 0x55E",
                    "label loadSlot9Voice",
                    "mov rbx, [rsp + 0x30]",
                    "add rsp, 0x20",
                    "pop rdi",
                    $"{hooks.Utilities.GetAbsoluteJumpMnemonics(address + 15, true)}"
                };
                _isTheAnswerSetHook = hooks.CreateAsmHook(asm, address, AsmHookBehaviour.DoNotExecuteOriginal).Activate();
            });

            Utils.SigScan("B8 A2 02 00 00 48 8B 5C 24 ?? 48 83 C4 20 5F C3 0F B7 81 ?? ?? ?? ?? 83 C0 FE", "AffinityWind", address =>
            {
                string[] asm =
                {
                    "use64",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(IsTheAnswerSet, out _isTheAnswerSetReverseWrapper)}",
                    $"cmp rax, {(int)Scenario.Answer}",
                    "je metisVoice",
                    "mov eax, 0x2A2",
                    "jmp loadSlot9Voice",
                    "label metisVoice",
                    "mov eax, 0x55D",
                    "label loadSlot9Voice",
                    "mov rbx, [rsp + 0x30]",
                    "add rsp, 0x20",
                    "pop rdi",
                    $"{hooks.Utilities.GetAbsoluteJumpMnemonics(address + 15, true)}"
                };
                _isTheAnswerSetHook = hooks.CreateAsmHook(asm, address, AsmHookBehaviour.DoNotExecuteOriginal).Activate();
            });

            Utils.SigScan("B8 A6 02 00 00 48 8B 5C 24 ?? 48 83 C4 20 5F C3 0F B7 81 ?? ?? ?? ?? 83 C0 FE", "AffinityAlmighty", address =>
            {
                string[] asm =
                {
                    "use64",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(IsTheAnswerSet, out _isTheAnswerSetReverseWrapper)}",
                    $"cmp rax, {(int)Scenario.Answer}",
                    "je metisVoice",
                    "mov eax, 0x2A6",
                    "jmp loadSlot9Voice",
                    "label metisVoice",
                    "mov eax, 0x561",
                    "label loadSlot9Voice",
                    "mov rbx, [rsp + 0x30]",
                    "add rsp, 0x20",
                    "pop rdi",
                    $"{hooks.Utilities.GetAbsoluteJumpMnemonics(address + 15, true)}"
                };
                _isTheAnswerSetHook = hooks.CreateAsmHook(asm, address, AsmHookBehaviour.DoNotExecuteOriginal).Activate();
            });

            Utils.SigScan("B8 A4 02 00 00 48 8B 5C 24 ?? 48 83 C4 20 5F C3 0F B7 81 ?? ?? ?? ?? 83 C0 FE", "AffinityLight", address =>
            {
                string[] asm =
                {
                    "use64",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(IsTheAnswerSet, out _isTheAnswerSetReverseWrapper)}",
                    $"cmp rax, {(int)Scenario.Answer}",
                    "je metisVoice",
                    "mov eax, 0x2A4",
                    "jmp loadSlot9Voice",
                    "label metisVoice",
                    "mov eax, 0x55F",
                    "label loadSlot9Voice",
                    "mov rbx, [rsp + 0x30]",
                    "add rsp, 0x20",
                    "pop rdi",
                    $"{hooks.Utilities.GetAbsoluteJumpMnemonics(address + 15, true)}"
                };
                _isTheAnswerSetHook = hooks.CreateAsmHook(asm, address, AsmHookBehaviour.DoNotExecuteOriginal).Activate();
            });

            Utils.SigScan("B8 A5 02 00 00 48 8B 5C 24 ?? 48 83 C4 20 5F C3 48 8B 5C 24 ?? B8 ?? ?? ?? ??", "AffinityDark", address =>
            {
                string[] asm =
                {
                    "use64",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(IsTheAnswerSet, out _isTheAnswerSetReverseWrapper)}",
                    $"cmp rax, {(int)Scenario.Answer}",
                    "je metisVoice",
                    "mov eax, 0x2A5",
                    "jmp loadSlot9Voice",
                    "label metisVoice",
                    "mov eax, 0x560",
                    "label loadSlot9Voice",
                    "mov rbx, [rsp + 0x30]",
                    "add rsp, 0x20",
                    "pop rdi",
                    $"{hooks.Utilities.GetAbsoluteJumpMnemonics(address + 15, true)}"
                };
                _isTheAnswerSetHook = hooks.CreateAsmHook(asm, address, AsmHookBehaviour.DoNotExecuteOriginal).Activate();
            });

            Utils.SigScan("B8 74 02 00 00 48 83 C4 20 5B C3 B8 B5 02 00 00", "HealSkill", address =>
            {
                string[] asm =
                {
                    "use64",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(IsTheAnswerSet, out _isTheAnswerSetReverseWrapper)}",
                    $"cmp rax, {(int)Scenario.Answer}",
                    "je metisVoice",
                    "mov eax, 0x274",
                    "jmp loadSlot9Voice",
                    "label metisVoice",
                    "mov eax, 0x528",
                    "label loadSlot9Voice",
                    "add rsp, 0x20",
                    "pop rbx",
                    $"{hooks.Utilities.GetAbsoluteJumpMnemonics(address + 10, true)}"
                };
                _isTheAnswerSetHook = hooks.CreateAsmHook(asm, address, AsmHookBehaviour.DoNotExecuteOriginal).Activate();
            });

            Utils.SigScan("B8 75 02 00 00 48 83 C4 20 5B C3 B8 B6 02 00 00", "HealItem", address =>
            {
                string[] asm =
                {
                    "use64",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(IsTheAnswerSet, out _isTheAnswerSetReverseWrapper)}",
                    $"cmp rax, {(int)Scenario.Answer}",
                    "je metisVoice",
                    "mov eax, 0x275",
                    "jmp loadSlot9Voice",
                    "label metisVoice",
                    "mov eax, 0x529",
                    "label loadSlot9Voice",
                    "add rsp, 0x20",
                    "pop rbx",
                    $"{hooks.Utilities.GetAbsoluteJumpMnemonics(address + 10, true)}"
                };
                _isTheAnswerSetHook = hooks.CreateAsmHook(asm, address, AsmHookBehaviour.DoNotExecuteOriginal).Activate();
            });

            Utils.SigScan("B8 6F 02 00 00 48 83 C4 20 5B C3 B8 B0 02 00 00", "BackupArrive", address =>
            {
                string[] asm =
                {
                    "use64",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(IsTheAnswerSet, out _isTheAnswerSetReverseWrapper)}",
                    $"cmp rax, {(int)Scenario.Answer}",
                    "je metisVoice",
                    "mov eax, 0x26F",
                    "jmp loadSlot9Voice",
                    "label metisVoice",
                    "mov eax, 0x596",
                    "label loadSlot9Voice",
                    "add rsp, 0x20",
                    "pop rbx",
                    $"{hooks.Utilities.GetAbsoluteJumpMnemonics(address + 10, true)}"
                };
                _isTheAnswerSetHook = hooks.CreateAsmHook(asm, address, AsmHookBehaviour.DoNotExecuteOriginal).Activate();
            });

            Utils.SigScan("B8 97 02 00 00 E9 ?? ?? ?? ?? 48 8B 43 38", "4EnemiesLeft", address =>
            {
                string[] asm =
                {
                    "use64",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(IsTheAnswerSet, out _isTheAnswerSetReverseWrapper)}",
                    $"cmp rax, {(int)Scenario.Answer}",
                    "je metisVoice",
                    "mov eax, 0x297",
                    "jmp loadSlot9Voice",
                    "label metisVoice",
                    "mov eax, 0x552",
                    "label loadSlot9Voice",
                    $"{hooks.Utilities.GetAbsoluteJumpMnemonics(address + 320, true)}"
                };
                _isTheAnswerSetHook = hooks.CreateAsmHook(asm, address, AsmHookBehaviour.DoNotExecuteOriginal).Activate();
            });

            Utils.SigScan("B8 98 02 00 00 E9 ?? ?? ?? ?? 48 8B 43 38", "3EnemiesLeft", address =>
            {
                string[] asm =
                {
                    "use64",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(IsTheAnswerSet, out _isTheAnswerSetReverseWrapper)}",
                    $"cmp rax, {(int)Scenario.Answer}",
                    "je metisVoice",
                    "mov eax, 0x298",
                    "jmp loadSlot9Voice",
                    "label metisVoice",
                    "mov eax, 0x553",
                    "label loadSlot9Voice",
                    $"{hooks.Utilities.GetAbsoluteJumpMnemonics(address + 205, true)}"
                };
                _isTheAnswerSetHook = hooks.CreateAsmHook(asm, address, AsmHookBehaviour.DoNotExecuteOriginal).Activate();
            });

            Utils.SigScan("B8 99 02 00 00 EB 5F 48 8B 43 38", "2EnemiesLeft", address =>
            {
                string[] asm =
                {
                    "use64",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(IsTheAnswerSet, out _isTheAnswerSetReverseWrapper)}",
                    $"cmp rax, {(int)Scenario.Answer}",
                    "je metisVoice",
                    "mov eax, 0x299",
                    "jmp loadSlot9Voice",
                    "label metisVoice",
                    "mov eax, 0x554",
                    "label loadSlot9Voice",
                    $"{hooks.Utilities.GetAbsoluteJumpMnemonics(address + 102, true)}"
                };
                _isTheAnswerSetHook = hooks.CreateAsmHook(asm, address, AsmHookBehaviour.DoNotExecuteOriginal).Activate();
            });

            Utils.SigScan("B8 9A 02 00 00 EB 05 B8 FF FF FF FF 4C 8D 9C 24 ?? ?? ?? ??", "1EnemyLeft", address =>
            {
                string[] asm =
                {
                    "use64",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(IsTheAnswerSet, out _isTheAnswerSetReverseWrapper)}",
                    $"cmp rax, {(int)Scenario.Answer}",
                    "je metisVoice",
                    "mov eax, 0x29A",
                    "jmp loadSlot9Voice",
                    "label metisVoice",
                    "mov eax, 0x555",
                    "label loadSlot9Voice",
                    $"{hooks.Utilities.GetAbsoluteJumpMnemonics(address + 12, true)}"
                };
                _isTheAnswerSetHook = hooks.CreateAsmHook(asm, address, AsmHookBehaviour.DoNotExecuteOriginal).Activate();
            });

            Utils.SigScan("B8 5C 04 00 00 48 83 C4 20 5B C3 B8 C8 02 00 00", "FollowUp", address =>
            {
                string[] asm =
                {
                    "use64",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(IsTheAnswerSet, out _isTheAnswerSetReverseWrapper)}",
                    $"cmp rax, {(int)Scenario.Answer}",
                    "je metisVoice",
                    "mov eax, 0x45C",
                    "jmp loadSlot9Voice",
                    "label metisVoice",
                    "mov eax, 0x596",
                    "label loadSlot9Voice",
                    "add rsp, 0x20",
                    "pop rbx",
                    $"{hooks.Utilities.GetAbsoluteJumpMnemonics(address + 10, true)}"
                };
                _isTheAnswerSetHook = hooks.CreateAsmHook(asm, address, AsmHookBehaviour.DoNotExecuteOriginal).Activate();
            });
        }
        [Function(new[] { Register.rax, Register.r13 }, Register.rax, true)]
        private delegate Scenario IsTheAnswerSetDelegate();
    }
}