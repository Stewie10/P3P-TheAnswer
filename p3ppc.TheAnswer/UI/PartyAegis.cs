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

namespace p3ppc.TheAnswer.UI
{
    internal unsafe class PartyAegis
    {
        private Memory _memory;
        private IAsmHook _isTheAnswerSetHook;
        private BitCheckDelegate _bitCheckHook;
        private IReverseWrapper<IsTheAnswerSetDelegate> _isTheAnswerSetReverseWrapper;
        private IReverseWrapper<BitCheckDelegate> _bitCheckWrapper;

        [Function(CallingConventions.Microsoft)]
        private delegate long BitCheckDelegate(int bitId);

        internal void Hook(IReloadedHooks hooks)
        {
            _memory = Memory.Instance;
            string partyBin = "camp/party/party.bin";
            var partyBinPtr = (char**)_memory.Allocate((nuint)(sizeof(nuint) * partyBin.Length)).Address;
            var stringBytes = Encoding.ASCII.GetBytes(partyBin);
            var stringAddress = _memory.Allocate((nuint)stringBytes.Length).Address;
            _memory.WriteRaw(stringAddress, stringBytes);
            partyBinPtr = (char**)stringAddress;

            string partyBinAGS = "camp/party/AGS_party.bin";
            var partyBinAGSPtr = (char**)_memory.Allocate((nuint)(sizeof(nuint) * partyBinAGS.Length)).Address;
            var stringBytesAGS = Encoding.ASCII.GetBytes(partyBinAGS);
            var stringAddressAGS = _memory.Allocate((nuint)stringBytesAGS.Length).Address;
            _memory.WriteRaw(stringAddressAGS, stringBytesAGS);
            partyBinAGSPtr = (char**)stringAddressAGS;

            string partyBinAGS2 = "camp/party/AGS2_party.bin";
            var partyBinAGS2Ptr = (char**)_memory.Allocate((nuint)(sizeof(nuint) * partyBinAGS2.Length)).Address;
            var stringBytesAGS2 = Encoding.ASCII.GetBytes(partyBinAGS2);
            var stringAddressAGS2 = _memory.Allocate((nuint)stringBytesAGS2.Length).Address;
            _memory.WriteRaw(stringAddressAGS2, stringBytesAGS2);
            partyBinAGS2Ptr = (char**)stringAddressAGS2;

            Utils.SigScan("40 53 48 83 EC 20 8B D9 48 8D 0D ?? ?? ?? ?? E8 ?? ?? ?? ?? 8B C3 99 83 E2 1F 03 C2 8B C8 83 E0 1F 2B C2", "BitCheck", address =>
            {
                _bitCheckHook = hooks.CreateWrapper<BitCheckDelegate>(address, out _);
            });

            Utils.SigScan("48 8D 0D ?? ?? ?? ?? E8 ?? ?? ?? ?? 48 89 83 ?? ?? ?? ?? 48 85 C0 75 15 8B 15 ?? ?? ?? ?? 48 8D 0D ?? ?? ?? ?? 83 C2 0F E8 ?? ?? ?? ?? 66 89 B3 ?? ?? ?? ??", "PartyAegis", address =>
            {
                nuint partyBinPtrOff = (nuint)partyBinPtr;
                nuint partyBinAGSPtrOff = (nuint)partyBinAGSPtr;
                nuint partyBinAGS2PtrOff = (nuint)partyBinAGS2Ptr;
                string[] asm =
                {
                    "use64",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(IsTheAnswerSet, out _isTheAnswerSetReverseWrapper)}",
                    $"cmp rax, {(int)Scenario.Answer}",
                    "je AegisParty",
                    "xor edx, edx",
                    $"lea rcx, [qword {partyBinPtrOff}]",
                    $"{hooks.Utilities.GetAbsoluteJumpMnemonics(address + 7, true)}",
                    "label AegisParty",
                    "mov ecx, 0x2F0",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(_bitCheckHook, out _bitCheckWrapper)}",
                    "test eax, eax",
                    "jne altAegisParty",
                    "xor edx, edx",
                    $"lea rcx, [qword {partyBinAGSPtrOff}]",
                    $"{hooks.Utilities.GetAbsoluteJumpMnemonics(address + 7, true)}",
                    "label altAegisParty",
                    "xor edx, edx",
                    $"lea rcx, [qword {partyBinAGS2PtrOff}]"
                };
                _isTheAnswerSetHook = hooks.CreateAsmHook(asm, address, AsmHookBehaviour.DoNotExecuteOriginal).Activate();
            });
        }
        [Function(new[] { Register.rax, Register.r13 }, Register.rax, true)]
        private delegate Scenario IsTheAnswerSetDelegate();
    }
}