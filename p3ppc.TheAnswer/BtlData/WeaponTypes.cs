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
    internal unsafe class WeaponTypes
    {
        private Memory _memory;
        private IAsmHook _isTheAnswerSetHook;
        private GetCharEquipmentDelegate _getCharEquipmentHook;
        private GetMultipleEquipDelegate _getMultipleEquipHook;
        private SetMultipleEquipDelegate _setMultipleEquipHook;
        private SetCharEquipmentDelegate _setCharEquipmentHook;
        private FemcDelegate _femcHook;
        private IReverseWrapper<IsTheAnswerSetDelegate> _isTheAnswerSetReverseWrapper;
        private IReverseWrapper<GetCharEquipmentDelegate> _getCharEquipmentWrapper;
        private IReverseWrapper<GetMultipleEquipDelegate> _getMultipleEquipWrapper;
        private IReverseWrapper<SetMultipleEquipDelegate> _setMultipleEquipWrapper;
        private IReverseWrapper<SetCharEquipmentDelegate> _setCharEquipmentWrapper;
        private IReverseWrapper<FemcDelegate> _femcWrapper;

        [Function(CallingConventions.Microsoft)]
        private delegate short GetCharEquipmentDelegate(short charID, short type);

        [Function(CallingConventions.Microsoft)]
        private delegate long GetMultipleEquipDelegate(short param_1);

        [Function(CallingConventions.Microsoft)]
        private delegate long SetMultipleEquipDelegate(short param_1, short param_2);

        [Function(CallingConventions.Microsoft)]
        private delegate void SetCharEquipmentDelegate(short charID, short type, short item);

        [Function(CallingConventions.Microsoft)]
        private delegate bool FemcDelegate();

        internal void Hook(IReloadedHooks hooks)
        {
            _memory = Memory.Instance;

            Utils.SigScan("48 89 5C 24 ?? 57 48 83 EC 20 0F B7 F9 48 0F BF DA", "GetCharEquipment", address =>
            {
                _getCharEquipmentHook = hooks.CreateWrapper<GetCharEquipmentDelegate>(address, out _);
            });

            Utils.SigScan("40 53 48 83 EC 20 48 0F BF D9 48 8D 0D ?? ?? ?? ?? E8 ?? ?? ?? ?? 48 8B 05 ?? ?? ?? ?? 48 6B CB 38 8B 44 01 24 48 83 C4 20 5B C3", "GetMultipleEquip", address =>
            {
                _getMultipleEquipHook = hooks.CreateWrapper<GetMultipleEquipDelegate>(address, out _);
            });

            Utils.SigScan("48 89 5C 24 ?? 57 48 83 EC 20 0F B7 F9 0F B7 DA 48 8D 0D ?? ?? ?? ?? E8 ?? ?? ?? ?? F6 05 ?? ?? ?? ?? ?? 74 0B 66 83 FB 01 75 05 BB ?? ?? ?? ?? 0F BF C3 48 8B 5C 24 ?? 83 C0 04 44 0F B6 C0 48 0F BF C7", "SetMultipleEquip", address =>
            {
                _setMultipleEquipHook = hooks.CreateWrapper<SetMultipleEquipDelegate>(address, out _);
            });

            Utils.SigScan("E8 ?? ?? ?? ?? 0F B7 CE E8 ?? ?? ?? ?? FE C8", "SetCharacterEquipment", address =>
            {
                _setCharEquipmentHook = hooks.CreateWrapper<SetCharEquipmentDelegate>(address, out _);
            });

            Utils.SigScan("48 83 EC 28 48 8D 0D ?? ?? ?? ?? E8 ?? ?? ?? ?? 0F B6 05 45 AD 10 03 C1 E8 07 48 83 C4 28 C3", "IsFemc", address =>
            {
                _femcHook = hooks.CreateWrapper<FemcDelegate>(address, out _);
            });

            Utils.SigScan("E8 ?? ?? ?? ?? 85 C0 0F 94 D0 04 08 48 83 C4 20 5B C3 48 8B 1D ?? ?? ?? ??", "WeaponTypes", address =>
            {
                string[] asm =
                {
                    "use64",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(_femcHook, out _femcWrapper)}",
                    "test eax, eax",
                    "je makotoWeapon",
                    "mov ecx, 0x63",
                    "xor edx, edx",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(_getCharEquipmentHook, out _getCharEquipmentWrapper)}",
                    "mov ecx, eax",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(_getMultipleEquipHook, out _getMultipleEquipWrapper)}",
                    "mov ecx, [rax + 4]",
                    "cmp ecx, 0x10000",
                    "je femcWeapon",
                    "cmp ecx, 0x100",
                    "je femcWeapon",
                    "cmp ecx, 0x4000",
                    "je gunWeapon",
                    "cmp ecx, 0x40",
                    "je gunWeapon",
                    "label femcWeapon",
                    "mov al, 8",
                    "add rsp, 0x20",
                    "pop rbx",
                    $"{hooks.Utilities.GetAbsoluteJumpMnemonics(address + 17, true)}",
                    "label gunWeapon",
                    "mov al, 7",
                    "add rsp, 0x20",
                    "pop rbx",
                    $"{hooks.Utilities.GetAbsoluteJumpMnemonics(address + 17, true)}",
                    "label makotoWeapon",
                    "mov ecx, 1",
                    "xor edx, edx",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(_getCharEquipmentHook, out _getCharEquipmentWrapper)}",
                    "mov ecx, eax",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(_getMultipleEquipHook, out _getMultipleEquipWrapper)}",
                    "mov ecx, [rax + 4]",
                    "cmp ecx, 0x200",
                    "je oneHandWeapon",
                    "cmp ecx, 2",
                    "je oneHandWeapon",
                    "cmp ecx, 0x4000",
                    "je gunWeapon2",
                    "cmp ecx, 0x40",
                    "je gunWeapon2",
                    "label oneHandWeapon",
                    "mov al, 0",
                    "add rsp, 0x20",
                    "pop rbx",
                    $"{hooks.Utilities.GetAbsoluteJumpMnemonics(address + 17, true)}",
                    "label gunWeapon2",
                    "mov al, 7",
                    "add rsp, 0x20",
                    "pop rbx",
                    $"{hooks.Utilities.GetAbsoluteJumpMnemonics(address + 17, true)}"
                };
                _isTheAnswerSetHook = hooks.CreateAsmHook(asm, address, AsmHookBehaviour.DoNotExecuteOriginal).Activate();
            });
        }
        [Function(new[] { Register.rax, Register.r13 }, Register.rax, true)]
        private delegate Scenario IsTheAnswerSetDelegate();
    }
}