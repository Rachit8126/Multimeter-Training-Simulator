using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;

namespace MultimeterTrainingSimulator.Model
{
    public partial class MotorModel
    {
        [AutoStaticsCleanup]
        public static readonly Dictionary<(SlotType, SlotType), float> WIRE_PAIR_RESISTANCE_DICT = new()
        {
            { (SlotType.WIRE_A, SlotType.WIRE_B), 300 },
            { (SlotType.WIRE_A, SlotType.WIRE_C), 400 }
        };
    }

    public enum SlotType
    {
        WIRE_A,
        WIRE_B,
        WIRE_C
    }
}

