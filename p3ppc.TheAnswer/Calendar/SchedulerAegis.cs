using IniParser;
using Reloaded.Hooks.Definitions;
using Reloaded.Hooks.Definitions.Enums;
using Reloaded.Hooks.Definitions.X64;
using Reloaded.Memory;
using Reloaded.Memory.SigScan.ReloadedII.Interfaces;
using Reloaded.Mod.Interfaces;
using System;
using System.Text;
using static p3ppc.TheAnswer.Calendar.GojituDrawDateWork;
using static p3ppc.TheAnswer.Enums.ScenarioMode;
using static p3ppc.TheAnswer.FieldOffsets.LoadFile;
using static p3ppc.TheAnswer.HFileSetupWork;
using static p3ppc.TheAnswer.IsTheAnswer;
using static p3ppc.TheAnswer.KwlnTask.KwlnTaskP3P;
using static Reloaded.Hooks.Definitions.X64.FunctionAttribute;
using static System.Runtime.InteropServices.JavaScript.JSType;
using IReloadedHooks = Reloaded.Hooks.ReloadedII.Interfaces.IReloadedHooks;

namespace p3ppc.TheAnswer.Calendar
{
    internal unsafe class SchedulerAegis
    {
        private Memory _memory;
        private IAsmHook _isTheAnswerSetHook;
        private StringFormatDelegate _stringFormatHook;
        internal ProcessRelatedDelegate _processRelatedHook;
        private GetDayDelegate _getDayHook;
        private GetTimeDelegate _getTimeHook;
        private EveningFlagDelegate _eveningFlagHook;
        private LoadSprDelegate _loadSprHook;
        private RenderRelatedDelegate _renderRelatedHook;
        private BitCheckDelegate _bitCheckHook;
        private RenderSprDelegate _renderSprHook;
        private FemcDelegate _femcHook;
        private DestroySprDataDelegate _destroySprDataHook;
        private IReverseWrapper<IsTheAnswerSetDelegate> _isTheAnswerSetReverseWrapper;
        private IReverseWrapper<StringFormatDelegate> _stringFormatWrapper;
        private IReverseWrapper<GetDayDelegate> _getDayWrapper;
        private IReverseWrapper<GetTimeDelegate> _getTimeWrapper;
        private IReverseWrapper<EveningFlagDelegate> _eveningFlagWrapper;
        private IReverseWrapper<LoadSprDelegate> _loadSprWrapper;
        private IReverseWrapper<RenderRelatedDelegate> _renderRelatedWrapper;
        private IReverseWrapper<BitCheckDelegate> _bitCheckWrapper;
        private IReverseWrapper<RenderSprDelegate> _renderSprReverseWrapper;
        internal IReverseWrapper<PartsDrawUpdateDelegate> _partsDrawUpdateWrapper;
        internal IReverseWrapper<PartsDrawDestroyDelegate> _partsDrawDestroyWrapper;
        private IReverseWrapper<CreateGojituDayPartsDrawDelegate> _createGojituDayPartsDrawReverseWrapper;

        [Function(CallingConventions.Microsoft)]
        private delegate nint StringFormatDelegate(nint param_1, string path, int id);

        [Function(CallingConventions.Microsoft)]
        internal delegate KwlnTaskk* ProcessRelatedDelegate(GojituDrawWork* param_1, string taskName, int priority, int param_4, uint param_5, void* taskFunction, void* destroyTaskFunction, void* workData);

        [Function(CallingConventions.Microsoft)]
        private delegate short GetDayDelegate();

        [Function(CallingConventions.Microsoft)]
        private delegate byte GetTimeDelegate();

        [Function(CallingConventions.Microsoft)]
        private delegate bool EveningFlagDelegate(FileData* time);

        [Function(CallingConventions.Microsoft)]
        private delegate FileData* LoadSprDelegate(string path);

        [Function(CallingConventions.Microsoft)]
        private delegate int RenderRelatedDelegate();

        [Function(CallingConventions.Microsoft)]
        private delegate bool BitCheckDelegate(int bitId);

        [Function(CallingConventions.Microsoft)]
        private delegate double RenderSprDelegate(float param_1, int sprIndex, float xPos, float yPos, byte r, byte g, byte b, byte a);

        [Function(CallingConventions.Microsoft)]
        private delegate bool FemcDelegate();

        [Function(CallingConventions.Microsoft)]
        private delegate void DestroySprDataDelegate(FileData* param_1);

        [Function(CallingConventions.Microsoft)]
        internal delegate void* PartsDrawUpdateDelegate(KwlnTaskk* task);

        [Function(CallingConventions.Microsoft)]
        internal delegate void* PartsDrawDestroyDelegate(KwlnTaskk* task);

        internal void Hook(IReloadedHooks hooks)
        {
            _memory = Memory.Instance;

            string schedularFile = "scheduler/scheduler_%02d.bf";
            var schedularFilePtr = (char**)_memory.Allocate((nuint)(sizeof(nuint) * schedularFile.Length)).Address;
            var stringBytes = Encoding.ASCII.GetBytes(schedularFile);
            var stringAddress = _memory.Allocate((nuint)stringBytes.Length).Address;
            _memory.WriteRaw(stringAddress, stringBytes);
            schedularFilePtr = (char**)stringAddress;

            string schedularFileAegis = "scheduler/scheduler_%02d_aegis.bf";
            var schedularFileAegisPtr = (char**)_memory.Allocate((nuint)(sizeof(nuint) * schedularFileAegis.Length)).Address;
            var stringBytesAegis = Encoding.ASCII.GetBytes(schedularFileAegis);
            var stringAddressAegis = _memory.Allocate((nuint)stringBytesAegis.Length).Address;
            _memory.WriteRaw(stringAddressAegis, stringBytesAegis);
            schedularFileAegisPtr = (char**)stringAddressAegis;

            _partsDrawUpdateWrapper = hooks.CreateReverseWrapper<PartsDrawUpdateDelegate>(UpdateGojituDayPartsDraw);
            _partsDrawDestroyWrapper = hooks.CreateReverseWrapper<PartsDrawDestroyDelegate>(DestroyGojituDayPartsDraw);

            Utils.SigScan("48 89 54 24 ?? 4C 89 44 24 ?? 4C 89 4C 24 ?? 53 56 57 48 83 EC 30 48 8B F9 48 8D 0D ?? ?? ?? ?? E8 ?? ?? ?? ?? 48 8B 5C 24 ?? 48 8D 74 24 ?? E8 ?? ?? ?? ??", "StringFormat", address =>
            {
                _stringFormatHook = hooks.CreateWrapper<StringFormatDelegate>(address, out _);
            });

            Utils.SigScan("48 89 5C 24 ?? 48 89 6C 24 ?? 56 41 56 41 57 48 83 EC 20 48 89 CD 45 89 CE 48 8D 0D ?? ?? ?? ?? 45 89 C7 48 89 D6 E8 ?? ?? ?? ?? 80 3E 00 75 15 8B 15 ?? ?? ?? ?? 48 8D 0D ?? ?? ?? ?? 83 C2 04 E8 ?? ?? ?? ?? 48 8B 0D ?? ?? ?? ?? 31 D2", "ProcessRelated", address =>
            {
                _processRelatedHook = hooks.CreateWrapper<ProcessRelatedDelegate>(address, out _);
            });

            Utils.SigScan("48 89 5C 24 ?? 48 89 74 24 ?? 57 48 83 EC 20 8B D9 49 8B F8 48 8D 0D ?? ?? ?? ?? 48 8B F2 E8 ?? ?? ?? ?? B8 ?? ?? ?? ?? 4C 8D 15 ?? ?? ?? ?? F7 EB 41 B9 ?? ?? ?? ?? 03 D3 C1 FA 08 8B C2 C1 E8 1F 03 D0 69 C2 ?? ?? ?? ?? 2B D8 45 33 C0 66 90", "GetDay", address =>
            {
                _getDayHook = hooks.CreateWrapper<GetDayDelegate>(address, out _);
            });

            Utils.SigScan("48 83 EC 28 48 8D 0D ?? ?? ?? ?? E8 68 8E 1C 00 0F B6 05 ?? ?? ?? ?? 48 83 C4 28 C3", "GetTime", address =>
            {
                _getTimeHook = hooks.CreateWrapper<GetTimeDelegate>(address, out _);
            });

            Utils.SigScan("48 83 EC 28 48 8D 0D ?? ?? ?? ?? E8 ?? ?? ?? ?? E8 ?? ?? ?? ?? 3C 05 75 09 48 83 C4 28 E9 ?? ?? ?? ?? 33 C0 48 83 C4 28 C3", "EveningFlag", address =>
            {
                _eveningFlagHook = hooks.CreateWrapper<EveningFlagDelegate>(address, out _);
            });

            Utils.SigScan("40 53 48 83 EC 20 48 89 CB 48 8D 0D ?? ?? ?? ?? E8 ?? ?? ?? ?? 8B 15 ?? ?? ?? ?? 48 8D 0D ?? ?? ?? ?? 83 C2 02 E8 ?? ?? ?? ?? 8B 15 ?? ?? ?? ?? 81 F2 ?? ?? ?? ?? B9 ?? ?? ?? ?? 41 B8 ?? ?? ?? ?? E8 ?? ?? ?? ?? 48 89 C2 31 C0 66 89 02 48 89 D0 48 29 D8", "LoadSpr", address =>
            {
                _loadSprHook = hooks.CreateWrapper<LoadSprDelegate>(address, out _);
            });

            Utils.SigScan("48 83 EC 28 48 8D 0D ?? ?? ?? ?? E8 C8 04 07 00 48 8B 05 ?? ?? ?? ?? 48 83 C4 28 C3", "RenderRelated", address =>
            {
                _renderRelatedHook = hooks.CreateWrapper<RenderRelatedDelegate>(address, out _);
            });

            Utils.SigScan("40 53 48 83 EC 20 8B D9 48 8D 0D ?? ?? ?? ?? E8 ?? ?? ?? ?? 8B C3 99 83 E2 1F 03 C2 8B C8 83 E0 1F 2B C2", "BitCheck", address =>
            {
                _bitCheckHook = hooks.CreateWrapper<BitCheckDelegate>(address, out _);
            });

            Utils.SigScan("48 89 5C 24 ?? 57 48 81 EC ?? ?? ?? ?? 0F 29 B4 24 ?? ?? ?? ?? 48 8B F9 0F 29 7C 24 ?? 48 8D 0D ?? ?? ?? ?? 0F 28 FA 0F 28 F3 8B DA E8 ?? ?? ?? ?? F3 0F 10 05", "RenderSpr", address =>
            {
                _renderSprHook = hooks.CreateWrapper<RenderSprDelegate>(address, out _);
            });

            Utils.SigScan("48 83 EC 28 48 8D 0D ?? ?? ?? ?? E8 ?? ?? ?? ?? 0F B6 05 45 AD 10 03 C1 E8 07 48 83 C4 28 C3", "IsFemc", address =>
            {
                _femcHook = hooks.CreateWrapper<FemcDelegate>(address, out _);
            });

            Utils.SigScan("48 89 5C 24 ?? 48 89 6C 24 ?? 48 89 74 24 ?? 57 48 83 EC 20 48 89 CF 48 8D 0D ?? ?? ?? ?? E8 ?? ?? ?? ?? 48 8B 8F ?? ?? ?? ?? 31 ED 48 8B 87 ?? ?? ?? ?? 48 85 C9 75 33 48 85 C0 75 09 48 89 2D ?? ?? ?? ??", "DestroySprData", address =>
            {
                _destroySprDataHook = hooks.CreateWrapper<DestroySprDataDelegate>(address, out _);
            });

            Utils.SigScan("85 C0 0F 84 ?? ?? ?? ?? 44 8B 05 ?? ?? ?? ?? 48 8D 15 ?? ?? ?? ?? 48 8D 4D B0 E8 ?? ?? ?? ?? 48 8B 05 ?? ?? ?? ?? 48 8D 4D B0 33 D2", "SchedulerAegis1AnswerSet", address => //This is due to sex select softlocking
            {
                string[] asm =
                {
                    "use64",
                    "test eax, eax",
                    "je skipFiles",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(IsTheAnswerSet, out _isTheAnswerSetReverseWrapper)}",
                    $"{hooks.Utilities.GetAbsoluteJumpMnemonics(address + 8, true)}",
                    "label skipFiles",
                    $"{hooks.Utilities.GetAbsoluteJumpMnemonics(address + 283, true)}"
                };
                _isTheAnswerSetHook = hooks.CreateAsmHook(asm, address, AsmHookBehaviour.DoNotExecuteOriginal).Activate();
            });

            Utils.SigScan("48 8D 15 ?? ?? ?? ?? 48 8D 4D B0 E8 ?? ?? ?? ?? 48 8B 05 ?? ?? ?? ?? 48 8D 4D B0 33 D2 48 63 B0 ?? ?? ?? ??", "SchedulerAegis1", address =>
            {
                nuint schedularFilePtrOff = (nuint)schedularFilePtr;
                nuint schedularFileAegisPtrOff = (nuint)schedularFileAegisPtr;
                string[] asm =
                {
                    "use64",
                    $"cmp rax, {(int)Scenario.Answer}",
                    "je AegisScheduler",
                    $"lea rdx, [qword {schedularFilePtrOff}]",
                    $"{hooks.Utilities.GetAbsoluteJumpMnemonics(address + 7, true)}",
                    "label AegisScheduler",
                    $"lea rdx, [qword {schedularFileAegisPtrOff}]"
                };
                _isTheAnswerSetHook = hooks.CreateAsmHook(asm, address, AsmHookBehaviour.DoNotExecuteOriginal).Activate();
            });

            Utils.SigScan("74 15 8B 15 ?? ?? ?? ?? 48 8D 0D ?? ?? ?? ?? 83 C2 02 E8 ?? ?? ?? ?? 44 8B C7", "SchedulerAegis2AnswerSet", address => //This is due to sex select softlocking
            {
                string[] asm =
                {
                    "use64",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(IsTheAnswerSet, out _isTheAnswerSetReverseWrapper)}",
                    $"{hooks.Utilities.GetAbsoluteJumpMnemonics(address + 23, true)}"
                };
                _isTheAnswerSetHook = hooks.CreateAsmHook(asm, address, AsmHookBehaviour.DoNotExecuteOriginal).Activate();
            });

            Utils.SigScan("48 8D 15 ?? ?? ?? ?? 48 8D 4D B0 E8 ?? ?? ?? ?? 33 D2 48 8D 4D B0 E8 ?? ?? ?? ?? BE ?? ?? ?? ?? 89 33", "SchedulerAegis2", address =>
            {
                nuint schedularFilePtrOff = (nuint)schedularFilePtr;
                nuint schedularFileAegisPtrOff = (nuint)schedularFileAegisPtr;
                string[] asm =
                {
                    "use64",
                    $"cmp rax, {(int)Scenario.Answer}",
                    "je AegisScheduler",
                    $"lea rdx, [qword {schedularFilePtrOff}]",
                    $"{hooks.Utilities.GetAbsoluteJumpMnemonics(address + 7, true)}",
                    "label AegisScheduler",
                    $"lea rdx, [qword {schedularFileAegisPtrOff}]"
                };
                _isTheAnswerSetHook = hooks.CreateAsmHook(asm, address, AsmHookBehaviour.DoNotExecuteOriginal).Activate();
            });

            Utils.SigScan("E8 ?? ?? ?? ?? 8B 0D ?? ?? ?? ?? 44 8B 4C 24 ?? 44 8B 44 24 ?? 0F B6 D0 33 C0 66 89 44 24 ?? 88 44 24 57 66 89 44 24 ?? 88 44 24 5F 8B 05 ?? ?? ?? ?? 89 44 24 60 0F B6 05 ?? ?? ?? ?? 88 44 24 64", "CallDayParts", address =>
            {
                string[] asm =
                {
                    "use64",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(IsTheAnswerSet, out _isTheAnswerSetReverseWrapper)}",
                    $"cmp rax, {(int)Scenario.Journey}",
                    "je playCalendar",
                    "mov ecx, ebx",
                    "mov r8d, esi",
                    "mov r9d, esi",
                    "movzx edx, al",
                    $"{hooks.Utilities.GetAbsoluteCallMnemonics(CreateGojituDayPartsDraw, out _createGojituDayPartsDrawReverseWrapper)}",
                    "label playCalendar"
                };
                _isTheAnswerSetHook = hooks.CreateAsmHook(asm, address, AsmHookBehaviour.ExecuteAfter).Activate();
            });
        }
        internal KwlnTaskk* CreateGojituDayPartsDraw(GojituDrawWork* param_1, int month, int day, uint time)
        {
            GojituDrawWork* work;
            KwlnTaskk* task;
            GojituDrawWork* date;

            work = (GojituDrawWork*)_rwCallocHook(1, sizeof(GojituDrawWork));
            if (work == null)
            {
                return null;
            }
            date = work;
            task = _processRelatedHook(param_1, "GojituDayPartsDraw", 510, 0, 0, (void*)_partsDrawUpdateWrapper.WrapperPointer, (void*)_partsDrawDestroyWrapper.WrapperPointer, work);
            if (task == null)
            {
                return null;
            }
            date->month = (byte)month;
            date->day = (byte)day;
            date->time = (byte)time;
            return task;
        }
        private void* UpdateGojituDayPartsDraw(KwlnTaskk* gojituPartsTask)
        {
            GojituDrawWork* work;
            bool eveningFlag;
            int getDay;
            uint getTime;
            long var6;

            work = (GojituDrawWork*)gojituPartsTask->workData;
            getDay = (int)work;

            switch (getDay)
            {
                case 0:
                    work->sprFile = _loadSprHook("camp/AGS_dayparts.spr");
                    work->state = 1;
                    break;
                case 1:
                    eveningFlag = _eveningFlagHook(work->sprFile);
                    if (eveningFlag)
                    {
                        work->state = 2;
                    }
                    break;
                case 2:
                    getDay = _getDayHook();
                    work->month = getDay;
                    work->day = getDay;
                    getTime = _getTimeHook();
                    work->time = getTime & 0xFF;
                    getDay = _renderRelatedHook();
                    var6 = DrawWorkRelated((GojituDrawWork*)getDay);
                    if (var6 != 0)
                    {
                        RenderAegisDayParts(gojituPartsTask, work->month, work->day, work->time);
                        getDay = _renderRelatedHook();
                        DrawWorkRelated((GojituDrawWork*)getDay);
                    }
                    break;       
            }
            return (void*)KWLNTASK_CONTINUE;
        }
        private void RenderAegisDayParts(KwlnTaskk* param_1, int month, int day, uint time)
        {
            GojituDrawWork* work;
            bool hideDate;
            bool darkHour;

            work = (GojituDrawWork*)param_1->workData;
            hideDate = _bitCheckHook(5149);
            darkHour = _bitCheckHook(5161);

            if ((!hideDate) && (hideDate = _bitCheckHook(5127)))
            {
                if (!hideDate)
                {
                    _renderSprHook(514.0f, 1, 23.0f, 50.0f, 99, 177, 255, 255);
                    if (!darkHour)
                    {
                        _renderSprHook(390.0f, 0, -8.0f, 50.0f, 62, 171, 99, 255);
                    }
                    else
                    {
                        if (!_femcHook())
                        {
                            _renderSprHook(390.0f, 0, -8.0f, 50.0f, 251, 155, 182, 255);
                        }
                        else
                        {
                            _renderSprHook(390.0f, 0, -8.0f, 50.0f, 99, 177, 255, 255);
                        }
                    }
                    if (((month == 3) && (day == 31)) && (time == 3))
                    {
                        if (!_femcHook())
                        {
                            _renderSprHook(416.0f, 9, 14.0f, 50.0f, 0, 0, 0, 255);
                        }
                        else
                        {
                            _renderSprHook(416.0f, 2, 14.0f, 50.0f, 0, 0, 0, 255);
                        }
                    }
                    else if (((month == 3) && (day == 31)) && (time == 5))
                    {
                        if (!_femcHook())
                        {
                            _renderSprHook(416.0f, 10, 14.0f, 50.0f, 0, 0, 0, 255);
                        }
                        else
                        {
                            _renderSprHook(416.0f, 3, 14.0f, 50.0f, 0, 0, 0, 255);
                        }
                    }
                    else if (((month == 3) && (day == 31)) && (time == 6))
                    {
                        if (!_femcHook())
                        {
                            _renderSprHook(416.0f, 11, 14.0f, 50.0f, 0, 0, 0, 255);
                        }
                        else
                        {
                            _renderSprHook(416.0f, 4, 14.0f, 50.0f, 0, 0, 0, 255);
                        }
                    }
                    else if (((month == 3) && (day == 30)) && (time == 6))
                    {
                        if (!_femcHook())
                        {
                            _renderSprHook(416.0f, 12, 14.0f, 50.0f, 0, 0, 0, 255);
                        }
                        else
                        {
                            _renderSprHook(416.0f, 5, 14.0f, 50.0f, 0, 0, 0, 255);
                        }
                    }
                    else if (((month == 3) && (day == 29)) && (time == 1))
                    {
                        if (!_femcHook())
                        {
                            _renderSprHook(416.0f, 13, 14.0f, 50.0f, 0, 0, 0, 255);
                        }
                        else
                        {
                            _renderSprHook(416.0f, 6, 14.0f, 50.0f, 0, 0, 0, 255);
                        }
                    }
                    else if (((month == 3) && (day == 29)) && (time == 5))
                    {
                        _renderSprHook(416.0f, 8, 14.0f, 50.0f, 0, 0, 0, 255);
                    }
                    else
                    {
                        if (!_femcHook())
                        {
                            _renderSprHook(416.0f, 14, 14.0f, 50.0f, 0, 0, 0, 255);
                        }
                        else
                        {
                            _renderSprHook(416.0f, 7, 14.0f, 50.0f, 0, 0, 0, 255);
                        }
                    }
                }
            }
            return;
        }
        private void* DestroyGojituDayPartsDraw(KwlnTaskk* gojituPartsTask)
        {
            GojituDrawWork* work;

            work = (GojituDrawWork*)gojituPartsTask->workData;
            if (work->sprFile != null)
            {
                _destroySprDataHook(work->sprFile);
                work->sprFile = null;
            }
            _setFreeMemoryHook(gojituPartsTask);
            return (void*)-1;
        }
        private int DrawWorkRelated(GojituDrawWork* param_1)
        {
            return param_1->unk10;
        }
        [Function(new[] { Register.rax, Register.r13 }, Register.rax, true)]
        private delegate Scenario IsTheAnswerSetDelegate();

        [Function(new[] { Register.rax }, Register.rax, true)]
        private delegate KwlnTaskk* CreateGojituDayPartsDrawDelegate(GojituDrawWork* param_1, int month, int day, uint time);
    }
}
