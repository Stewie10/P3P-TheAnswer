using Reloaded.Hooks.Definitions;
using Reloaded.Hooks.Definitions.Enums;
using Reloaded.Hooks.Definitions.X64;
using Reloaded.Memory;
using Reloaded.Memory.SigScan.ReloadedII.Interfaces;
using Reloaded.Mod.Interfaces;
using System;
using System.Runtime.CompilerServices;
using System.Text;
using static p3ppc.TheAnswer.Enums.ScenarioMode;
using static p3ppc.TheAnswer.IsTheAnswer;
using static Reloaded.Hooks.Definitions.X64.FunctionAttribute;
using IReloadedHooks = Reloaded.Hooks.ReloadedII.Interfaces.IReloadedHooks;

namespace p3ppc.TheAnswer.SaveData
{
    internal unsafe class PartyMemberInfo
    {
        private Memory _memory;
        private IAsmHook _isTheAnswerSetHook;
        private PartyMemberData1Delegate _partyMemberData1Hook;
        private PartyMemberData2Delegate _partyMemberData2Hook;
        private SetDayDelegate _setDayHook;
        private SetTimeofDayDelegate _setTimeofDayHook;
        private SetDateSettingDelegate _setDateSettingHook;
        private SetDay2Delegate _setDay2Hook;
        private SetTimeofDay2Delegate _setTimeofDay2Hook;
        private SetDateSetting2Delegate _setDateSetting2Hook;
        private IReverseWrapper<IsTheAnswerSetDelegate> _isTheAnswerSetReverseWrapper;
        private IReverseWrapper<PartyMemberData1Delegate> _partyMemberData1Wrapper;
        private IReverseWrapper<PartyMemberData2Delegate> _partyMemberData2Wrapper;
        private IReverseWrapper<SetDayDelegate> _setDayWrapper;
        private IReverseWrapper<SetTimeofDayDelegate> _setTimeofDayWrapper;
        private IReverseWrapper<SetDateSettingDelegate> _setDateSettingWrapper;
        private IReverseWrapper<SetDay2Delegate> _setDay2Wrapper;
        private IReverseWrapper<SetTimeofDay2Delegate> _setTimeofDay2Wrapper;
        private IReverseWrapper<SetDateSetting2Delegate> _setDateSetting2Wrapper;

        [Function(CallingConventions.Microsoft)]
        private delegate nint PartyMemberData1Delegate(short param_1, char param_2);

        [Function(CallingConventions.Microsoft)]
        private delegate nint PartyMemberData2Delegate(short param_1, int param_2);

        [Function(CallingConventions.Microsoft)]
        private delegate ushort SetDayDelegate(ushort day);

        [Function(CallingConventions.Microsoft)]
        private delegate ushort SetTimeofDayDelegate(ushort time);

        [Function(CallingConventions.Microsoft)]
        private delegate int SetDateSettingDelegate(int param_1);

        [Function(CallingConventions.Microsoft)]
        private delegate ushort SetDay2Delegate(ushort day);

        [Function(CallingConventions.Microsoft)]
        private delegate ushort SetTimeofDay2Delegate(ushort time);

        [Function(CallingConventions.Microsoft)]
        private delegate int SetDateSetting2Delegate(int param_1);

        internal void Hook(IReloadedHooks hooks)
        {

            Utils.SigScan("48 89 5C 24 ?? 57 48 83 EC 20 0F B7 D9 0F B6 FA 48 8D 0D ?? ?? ?? ?? E8 ?? ?? ?? ?? 66 83 FB 01 75 12 40 88 3D ?? ?? ?? ?? 48 8B 5C 24 ?? 48 83 C4 20 5F C3", "PartyMemberData1", address =>
            {
                _partyMemberData1Hook = hooks.CreateWrapper<PartyMemberData1Delegate>(address, out _);
            });

            Utils.SigScan("48 89 5C 24 ?? 57 48 83 EC 20 0F B7 D9 89 D7 48 8D 0D ?? ?? ?? ?? E8 ?? ?? ?? ?? 66 83 FB 01 75 11 89 3D ?? ?? ?? ?? 48 8B 5C 24 ?? 48 83 C4 20 5F C3", "PartyMemberData2", address =>
            {
                _partyMemberData2Hook = hooks.CreateWrapper<PartyMemberData2Delegate>(address, out _);
            });

            Utils.SigScan("40 53 48 83 EC 20 0F B6 D9 48 8D 0D 0C AE FF F1 E8 ?? ?? ?? ?? 88 1D ?? ?? ?? ?? 48 83 C4 20 5B C3", "SetTimeofDay", address =>
            {
                _setTimeofDayHook = hooks.CreateWrapper<SetTimeofDayDelegate>(address, out _);
            });

            Utils.SigScan("40 53 48 83 EC 20 0F BF D9 48 8D 0D ?? ?? ?? ?? E8 ?? ?? ?? ?? 81 25 ?? ?? ?? ?? ?? ?? ?? ?? 89 D9 66 89 1D ?? ?? ?? ?? E8 ?? ?? ?? ?? 8B 0D ?? ?? ?? ?? 81 F1 ?? ?? ?? ?? 39 C8 77 7D 48 8D 15 ?? ?? ?? ??", "SetDay", address =>
            {
                _setDayHook = hooks.CreateWrapper<SetDayDelegate>(address, out _);
            });

            Utils.SigScan("40 53 48 83 EC 20 89 CB 48 8D 0D 1D 12 02 F2 E8 ?? ?? ?? ?? 89 1D ?? ?? ?? ?? 48 83 C4 20 5B C3", "DayFlag", address =>
            {
                _setDateSettingHook = hooks.CreateWrapper<SetDateSettingDelegate>(address, out _);
            });

            Utils.SigScan("40 53 48 83 EC 20 0F B7 D9 48 8D 0D DC A0 04 F2 E8 ?? ?? ?? ?? 66 89 1D ?? ?? ?? ?? 48 83 C4 20 5B C3", "SetDay2", address =>
            {
                _setDay2Hook = hooks.CreateWrapper<SetDay2Delegate>(address, out _);
            });

            Utils.SigScan("40 53 48 83 EC 20 0F B6 D9 48 8D 0D BC 5C 04 F2 E8 ?? ?? ?? ?? 88 1D ?? ?? ?? ?? 48 83 C4 20 5B C3", "SetTimeofDay2", address =>
            {
                _setTimeofDay2Hook = hooks.CreateWrapper<SetTimeofDay2Delegate>(address, out _);
            });

            Utils.SigScan("40 53 48 83 EC 20 48 89 CB 48 8D 0D ?? ?? ?? ?? E8 ?? ?? ?? ?? 48 8D 0D ?? ?? ?? ?? E8 ?? ?? ?? ?? 48 85 C0 0F 84 ?? ?? ?? ?? 48 89 C1 48 89 7C 24 ??", "DayFlag2", address =>
            {
                _setDateSetting2Hook = hooks.CreateWrapper<SetDateSetting2Delegate>(address, out _);
            });

            Utils.SigScan("39 FB 75 16 40 0F B6 D7 0F B7 CB E8 ?? ?? ?? ?? 31 D2 0F B7 CB E8 ?? ?? ?? ?? BA ?? ?? ?? ??", "PartyMemberInfo1", address =>
            {
                string[] asm =
                {
                    "use64",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(IsTheAnswerSet, out _isTheAnswerSetReverseWrapper)}",
                    $"cmp rax, {(int)Scenario.Answer}",
                    "je aegisInfo1",
                    "cmp ebx, 1",
                    "jne skipToNextInfo",
                    "mov edx, 1",
                    "movzx ecx, bx",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(_partyMemberData1Hook, out _partyMemberData1Wrapper)}",
                    "jmp skipToNextInfo",
                    "label aegisInfo1",
                    "cmp ebx, 1",
                    "jne skipToNextInfo",
                    "mov edx, 0x14",
                    "movzx ecx, bx",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(_partyMemberData1Hook, out _partyMemberData1Wrapper)}",
                    "label skipToNextInfo",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(IsTheAnswerSet, out _isTheAnswerSetReverseWrapper)}",
                    $"cmp rax, {(int)Scenario.Answer}",
                    "je aegisInfo2",
                    "cmp ebx, 1",
                    "jne skipInfo",
                    "xor edx, edx",
                    "movzx ecx, bx",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(_partyMemberData2Hook, out _partyMemberData2Wrapper)}",
                    "jmp skipInfo",
                    "label aegisInfo2",
                    "cmp ebx, 1",
                    "jne skipInfo",
                    "mov edx, 0x2BCA",
                    "movzx ecx, bx",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(_partyMemberData2Hook, out _partyMemberData2Wrapper)}",
                    "label skipInfo",
                    $"{hooks.Utilities.GetAbsoluteJumpMnemonics(address + 26, true)}"
                };

                _isTheAnswerSetHook = hooks.CreateAsmHook(asm, address, AsmHookBehaviour.DoNotExecuteOriginal).Activate();
            });

            Utils.SigScan("B8 ?? ?? ?? ?? C7 44 24 ?? ?? ?? ?? ?? 0F B7 CB 66 89 44 24 ?? C7 44 24 ?? ?? ?? ?? ?? C7 44 24 ?? ?? ?? ?? ?? C7 44 24 ?? ?? ?? ?? ?? C7 44 24 ?? ?? ?? ?? ?? E8 ?? ?? ?? ?? 48 63 C3", "PartyMemberPersonas", address =>
            {
                string[] asm =
                {
                    "use64",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(IsTheAnswerSet, out _isTheAnswerSetReverseWrapper)}",
                    $"cmp rax, {(int)Scenario.Answer}",
                    "je answerPersonaSet",
                    "mov eax, 0xAE",
                    "mov dword [rsp + 0x20], 0xC00001",
                    "movzx ecx, bx",
                    "mov [rsp + 0x34], ax",
                    "mov dword [rsp + 0x24], 0xC400C2",
                    "mov dword [rsp + 0x28], 0xC800C6",
                    "mov dword [rsp + 0x2C], 0xCC00CA",
                    "mov dword [rsp + 0x30], 0xCF00CE",
                    $"{hooks.Utilities.GetAbsoluteJumpMnemonics(address + 53, true)}",
                    "label answerPersonaSet",
                    "mov eax, 0xC3",
                    "mov dword [rsp + 0x20], 0xC100C3",
                    "movzx ecx, bx",
                    "mov [rsp + 0x34], ax",
                    "mov dword [rsp + 0x24], 0xC500C2",
                    "mov dword [rsp + 0x28], 0xC900C7",
                    "mov dword [rsp + 0x2C], 0xCD00CB",
                    "mov dword [rsp + 0x30], 0xCF00D3",
                    $"{hooks.Utilities.GetAbsoluteJumpMnemonics(address + 53, true)}",
                };

                _isTheAnswerSetHook = hooks.CreateAsmHook(asm, address, AsmHookBehaviour.DoNotExecuteOriginal).Activate();
            });

            Utils.SigScan("B1 05 E8 ?? ?? ?? ?? B9 ?? ?? ?? ?? E8 ?? ?? ?? ?? 31 C9 E8 ?? ?? ?? ?? B9 ?? ?? ?? ?? E8 ?? ?? ?? ?? B1 05 E8 ?? ?? ?? ?? 31 C9 E8 ?? ?? ?? ?? BF ?? ?? ?? ?? 89 FB 0F 1F 40 00", "StartDate", address =>
            {
                string[] asm =
                {
                    "use64",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(IsTheAnswerSet, out _isTheAnswerSetReverseWrapper)}",
                    $"cmp rax, {(int)Scenario.Answer}",
                    "je answerDate",
                    "mov cl, 5",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(_setTimeofDayHook, out _setTimeofDayWrapper)}",
                    "mov ecx, 5",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(_setDayHook, out _setDayWrapper)}",
                    "xor ecx, ecx",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(_setDateSettingHook, out _setDateSettingWrapper)}",
                    "mov ecx, 5",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(_setDay2Hook, out _setDay2Wrapper)}",
                    "mov cl, 5",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(_setTimeofDay2Hook, out _setTimeofDay2Wrapper)}",
                    "xor ecx, ecx",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(_setDateSetting2Hook, out _setDateSetting2Wrapper)}",
                    "jmp endLabel",
                    "label answerDate",
                    "mov ecx, 3",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(_setTimeofDayHook, out _setTimeofDayWrapper)}",
                    "mov ecx, 0x16C",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(_setDayHook, out _setDayWrapper)}",
                    "mov ecx, 1",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(_setDateSettingHook, out _setDateSettingWrapper)}",
                    "mov ecx, 0x16C",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(_setDay2Hook, out _setDay2Wrapper)}",
                    "mov ecx, 3",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(_setTimeofDay2Hook, out _setTimeofDay2Wrapper)}",
                    "xor ecx, ecx",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(_setDateSetting2Hook, out _setDateSetting2Wrapper)}",
                    "label endLabel",
                    $"{hooks.Utilities.GetAbsoluteJumpMnemonics(address + 48, true)}",
                };

                _isTheAnswerSetHook = hooks.CreateAsmHook(asm, address, AsmHookBehaviour.DoNotExecuteOriginal).Activate();
            });

            Utils.SigScan("BA AE 00 00 00 45 85 F6 89 D9 66 0F 44 D3 E8 34 39 1B EE 89 E9 48 83 C4 30 41 5E", "ProtagStartPersona", address =>
            {
                string[] asm =
                {
                    "use64",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(IsTheAnswerSet, out _isTheAnswerSetReverseWrapper)}",
                    $"cmp rax, {(int)Scenario.Answer}",
                    "je answerSet",
                    "mov edx, 0xAE",
                    "test r14d, r14d",
                    "mov ecx, ebx",
                    $"{hooks.Utilities.GetAbsoluteJumpMnemonics(address + 10, true)}",
                    "label answerSet",
                    "mov edx, 0xC3",
                    "mov ecx, ebx",
                    $"{hooks.Utilities.GetAbsoluteJumpMnemonics(address + 14, true)}"
                };

                _isTheAnswerSetHook = hooks.CreateAsmHook(asm, address, AsmHookBehaviour.DoNotExecuteOriginal).Activate();
            });

            Utils.SigScan("BA AE 00 00 00 45 85 F6 89 D9 66 0F 44 D3 E8 A1 56 1A EE 89 E9 48 83 C4 30 41 5E", "ProtagStartPersona2", address =>
            {
                string[] asm =
                {
                    "use64",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(IsTheAnswerSet, out _isTheAnswerSetReverseWrapper)}",
                    $"cmp rax, {(int)Scenario.Answer}",
                    "je answerSet",
                    "mov edx, 0xAE",
                    "test r14d, r14d",
                    "mov ecx, ebx",
                    $"{hooks.Utilities.GetAbsoluteJumpMnemonics(address + 10, true)}",
                    "label answerSet",
                    "mov edx, 0xC3",
                    "mov ecx, ebx",
                    $"{hooks.Utilities.GetAbsoluteJumpMnemonics(address + 14, true)}"
                };

                _isTheAnswerSetHook = hooks.CreateAsmHook(asm, address, AsmHookBehaviour.DoNotExecuteOriginal).Activate();
            });

            Utils.SigScan("B9 ?? ?? ?? ?? E8 68 D8 1A EE BB ?? ?? ?? ?? 89 D9 E8 ?? ?? ?? ?? B1 06 E8 ?? ?? ?? ?? 44 89 F9 E8 ?? ?? ?? ?? 44 89 E2 8D 4B 2E", "StartDate1", address =>
            {
                string[] asm =
                {
                    "use64",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(IsTheAnswerSet, out _isTheAnswerSetReverseWrapper)}",
                    $"cmp rax, {(int)Scenario.Answer}",
                    "je answerSet",
                    "mov ecx, 5",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(_setDay2Hook, out _setDay2Wrapper)}",
                    "mov ebx, 1",
                    "mov ecx, ebx",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(_setDateSettingHook, out _setDateSettingWrapper)}",
                    "mov cl, 6",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(_setTimeofDay2Hook, out _setTimeofDay2Wrapper)}",
                    $"{hooks.Utilities.GetAbsoluteJumpMnemonics(address + 29, true)}",
                    "label answerSet",
                    "mov ecx, 0x16C",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(_setDay2Hook, out _setDay2Wrapper)}",
                    "mov ebx, 1",
                    "mov ecx, ebx",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(_setDateSettingHook, out _setDateSettingWrapper)}",
                    "mov ecx, 6",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(_setTimeofDay2Hook, out _setTimeofDay2Wrapper)}",
                    $"{hooks.Utilities.GetAbsoluteJumpMnemonics(address + 29, true)}"
                };

                _isTheAnswerSetHook = hooks.CreateAsmHook(asm, address, AsmHookBehaviour.DoNotExecuteOriginal).Activate();
            });

            Utils.SigScan("B9 ?? ?? ?? ?? E8 D5 F5 19 EE BB ?? ?? ?? ?? 89 D9 E8 ?? ?? ?? ?? B1 06 E8 ?? ?? ?? ?? 44 89 F9 E8 ?? ?? ?? ?? 44 89 E2 8D 4B 2E", "StartDate2", address =>
            {
                string[] asm =
                {
                    "use64",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(IsTheAnswerSet, out _isTheAnswerSetReverseWrapper)}",
                    $"cmp rax, {(int)Scenario.Answer}",
                    "je answerSet",
                    "mov ecx, 5",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(_setDay2Hook, out _setDay2Wrapper)}",
                    "mov ebx, 1",
                    "mov ecx, ebx",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(_setDateSettingHook, out _setDateSettingWrapper)}",
                    "mov cl, 6",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(_setTimeofDay2Hook, out _setTimeofDay2Wrapper)}",
                    $"{hooks.Utilities.GetAbsoluteJumpMnemonics(address + 29, true)}",
                    "label answerSet",
                    "mov ecx, 0x16C",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(_setDay2Hook, out _setDay2Wrapper)}",
                    "mov ebx, 1",
                    "mov ecx, ebx",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(_setDateSettingHook, out _setDateSettingWrapper)}",
                    "mov ecx, 3",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(_setTimeofDay2Hook, out _setTimeofDay2Wrapper)}",
                    $"{hooks.Utilities.GetAbsoluteJumpMnemonics(address + 29, true)}"
                };

                _isTheAnswerSetHook = hooks.CreateAsmHook(asm, address, AsmHookBehaviour.DoNotExecuteOriginal).Activate();
            });
        }
        [Function(new[] { Register.rax, Register.r13 }, Register.rax, true)]
        private delegate Scenario IsTheAnswerSetDelegate();
    }
}