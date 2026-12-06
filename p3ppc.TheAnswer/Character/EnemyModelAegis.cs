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

namespace p3ppc.TheAnswer.Character
{
    internal unsafe class EnemyModelAegis
    {
        private Memory _memory;
        private IAsmHook _isTheAnswerSetHook;
        private IReverseWrapper<IsTheAnswerSetDelegate> _isTheAnswerSetReverseWrapper;

        internal void Hook(IReloadedHooks hooks)
        {
            _memory = Memory.Instance;

            string enemyModel = "%senemy/em%03X.GMO";
            var enemyModelPtr = (char**)_memory.Allocate((nuint)(sizeof(nuint) * enemyModel.Length)).Address;
            var stringBytes = Encoding.ASCII.GetBytes(enemyModel);
            var stringAddress = _memory.Allocate((nuint)stringBytes.Length).Address;
            _memory.WriteRaw(stringAddress, stringBytes);
            enemyModelPtr = (char**)stringAddress;

            string enemyModelAegis = "%senemy/em%03Xf.GMO";
            var enemyModelAegisPtr = (char**)_memory.Allocate((nuint)(sizeof(nuint) * enemyModelAegis.Length)).Address;
            var stringBytesAegis = Encoding.ASCII.GetBytes(enemyModelAegis);
            var stringAddressAegis = _memory.Allocate((nuint)stringBytesAegis.Length).Address;
            _memory.WriteRaw(stringAddressAegis, stringBytesAegis);
            enemyModelAegisPtr = (char**)stringAddressAegis;

            Utils.SigScan("48 8D 15 ?? ?? ?? ?? EB 43 48 8D 15 ?? ?? ?? ?? EB 3A 48 8D 15 ?? ?? ?? ?? EB 31 48 8D 15 ?? ?? ?? ?? EB 28 4C 8D 05 ?? ?? ?? ?? 48 8B CF 48 8D 15 ?? ?? ?? ?? E8 ?? ?? ?? ?? EB 23", "EnemyModelAegis", address =>
            {
                nuint enemyModelPtrOff = (nuint)enemyModelPtr;
                nuint enemyModelAegisPtrOff = (nuint)enemyModelAegisPtr;
                string[] asm =
                {
                    "use64",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(IsTheAnswerSet, out _isTheAnswerSetReverseWrapper)}",
                    $"cmp rax, {(int)Scenario.Answer}",
                    "je enemyModelAegis",
                    $"lea rdx, [qword {enemyModelPtrOff}]",
                    $"{hooks.Utilities.GetAbsoluteJumpMnemonics(address + 7, true)}",
                    "label enemyModelAegis",
                    $"lea rdx, [qword {enemyModelAegisPtrOff}]"
                };
                _isTheAnswerSetHook = hooks.CreateAsmHook(asm, address, AsmHookBehaviour.DoNotExecuteOriginal).Activate();
            });
        }
        [Function(new[] { Register.rax, Register.r13 }, Register.rax, true)]
        private delegate Scenario IsTheAnswerSetDelegate();
    }
}