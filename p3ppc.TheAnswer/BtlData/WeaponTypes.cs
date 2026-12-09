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
        private GetWeaponTypeDelegate _getWeaponTypeHook;
        private FemcDelegate _femcHook;
        private IReverseWrapper<IsTheAnswerSetDelegate> _isTheAnswerSetReverseWrapper;
        private IReverseWrapper<GetCharEquipmentDelegate> _getCharEquipmentWrapper;
        private IReverseWrapper<GetWeaponTypeDelegate> _getWeaponTypeWrapper;
        private IReverseWrapper<FemcDelegate> _femcWrapper;

        [Function(CallingConventions.Microsoft)]
        private delegate short GetCharEquipmentDelegate(short charID, short type);

        [Function(CallingConventions.Microsoft)]
        private delegate short GetWeaponTypeDelegate(short type);

        [Function(CallingConventions.Microsoft)]
        private delegate bool FemcDelegate();

        internal void Hook(IReloadedHooks hooks)
        {
            _memory = Memory.Instance;

            Utils.SigScan("48 89 5C 24 ?? 57 48 83 EC 20 0F B7 F9 48 0F BF DA", "GetCharEquipment", address =>
            {
                _getCharEquipmentHook = hooks.CreateWrapper<GetCharEquipmentDelegate>(address, out _);
            });

            Utils.SigScan("40 53 48 83 EC 20 48 0F BF D9 48 8D 0D ?? ?? ?? ?? E8 ?? ?? ?? ?? 48 8B 05 ?? ?? ?? ?? 48 6B CB 38 8B 44 01 04 48 83 C4 20 5B C3", "GetWeaponType", address =>
            {
                _getWeaponTypeHook = hooks.CreateWrapper<GetWeaponTypeDelegate>(address, out _);
            });

            Utils.SigScan("48 83 EC 28 48 8D 0D ?? ?? ?? ?? E8 ?? ?? ?? ?? 0F B6 05 45 AD 10 03 C1 E8 07 48 83 C4 28 C3", "IsFemc", address =>
            {
                _femcHook = hooks.CreateWrapper<FemcDelegate>(address, out _);
            });

            Utils.SigScan("E8 ?? ?? ?? ?? 85 C0 0F 94 D0 04 08 48 83 C4 20 5B C3 48 8B 1D ?? ?? ?? ??", "AttackTypes", address =>
            {
                string[] asm =
                {
                    "use64",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(_femcHook, out _femcWrapper)}",
                    "test eax, eax",
                    "je makotoWeapon",
                    "mov ecx, 1",
                    "xor edx, edx",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(_getCharEquipmentHook, out _getCharEquipmentWrapper)}",
                    "movzx ecx, ax",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(_getWeaponTypeHook, out _getWeaponTypeWrapper)}",
                    "cmp eax, 0x10000",
                    "je femcWeapon",
                    "cmp eax, 0x100",
                    "je femcWeapon",
                    "cmp eax, 0x4000",
                    "je gunWeapon",
                    "cmp eax, 0x40",
                    "je gunWeapon",
                    "label femcWeapon",
                    "mov eax, 8",
                    "add rsp, 0x20",
                    "pop rbx",
                    $"{hooks.Utilities.GetAbsoluteJumpMnemonics(address + 17, true)}",
                    "label gunWeapon",
                    "mov eax, 7",
                    "add rsp, 0x20",
                    "pop rbx",
                    $"{hooks.Utilities.GetAbsoluteJumpMnemonics(address + 17, true)}",
                    "label makotoWeapon",
                    "mov ecx, 1",
                    "xor edx, edx",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(_getCharEquipmentHook, out _getCharEquipmentWrapper)}",
                    "movzx ecx, ax",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(_getWeaponTypeHook, out _getWeaponTypeWrapper)}",
                    "cmp eax, 0x200",
                    "je oneHandWeapon",
                    "cmp eax, 2",
                    "je oneHandWeapon",
                    "cmp eax, 0x4000",
                    "je gunWeapon2",
                    "cmp eax, 0x40",
                    "je gunWeapon2",
                    "label oneHandWeapon",
                    "mov eax, 0",
                    "add rsp, 0x20",
                    "pop rbx",
                    $"{hooks.Utilities.GetAbsoluteJumpMnemonics(address + 17, true)}",
                    "label gunWeapon2",
                    "mov eax, 7",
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