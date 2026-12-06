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

namespace p3ppc.TheAnswer.TblFiles
{
    internal unsafe class EnemyAegis
    {
        private Memory _memory;
        private IAsmHook _isTheAnswerSetHook;
        private IReverseWrapper<IsTheAnswerSetDelegate> _isTheAnswerSetReverseWrapper;

        internal void Hook(IReloadedHooks hooks)
        {
            _memory = Memory.Instance;

            string enemyBin = "field/table/enemy.bin";
            var enemyBinPtr = (char**)_memory.Allocate((nuint)(sizeof(nuint) * enemyBin.Length)).Address;
            var stringBytes = Encoding.ASCII.GetBytes(enemyBin);
            var stringAddress = _memory.Allocate((nuint)stringBytes.Length).Address;
            _memory.WriteRaw(stringAddress, stringBytes);
            enemyBinPtr = (char**)stringAddress;

            string enemyAegisBin = "field/table/enemy_aegis.bin";
            var enemyAegisBinPtr = (char**)_memory.Allocate((nuint)(sizeof(nuint) * enemyAegisBin.Length)).Address;
            var stringBytesAegis = Encoding.ASCII.GetBytes(enemyAegisBin);
            var stringAddressAegis = _memory.Allocate((nuint)stringBytesAegis.Length).Address;
            _memory.WriteRaw(stringAddressAegis, stringBytesAegis);
            enemyAegisBinPtr = (char**)stringAddressAegis;

            Utils.SigScan("48 8D 15 ?? ?? ?? ?? 48 8D 4C 24 ?? E8 ?? ?? ?? ?? 48 8D 54 24 ?? 48 8D 4C 24 ?? E8 ?? ?? ?? ?? 48 85 C0 75 24 31 D2", "EnemyAegis", address =>
            {
                nuint enemyBinPtrOff = (nuint)enemyBinPtr;
                nuint enemyAegisBinPtrOff = (nuint)enemyAegisBinPtr;
                string[] asm =
                {
                    "use64",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(IsTheAnswerSet, out _isTheAnswerSetReverseWrapper)}",
                    $"cmp rax, {(int)Scenario.Answer}",
                    "je enemyAegis",
                    $"lea rdx, [qword {enemyBinPtrOff}]",
                    $"{hooks.Utilities.GetAbsoluteJumpMnemonics(address + 7, true)}",
                    "label enemyAegis",
                    $"lea rdx, [qword {enemyAegisBinPtrOff}]"
                };
                _isTheAnswerSetHook = hooks.CreateAsmHook(asm, address, AsmHookBehaviour.DoNotExecuteOriginal).Activate();
            });
        }
        [Function(new[] { Register.rax, Register.r13 }, Register.rax, true)]
        private delegate Scenario IsTheAnswerSetDelegate();
    }
}