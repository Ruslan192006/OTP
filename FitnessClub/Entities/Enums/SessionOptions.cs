namespace FitnessClub.Entities.Enums;

[Flags]
public enum SessionOptions
{
    None = 0,
    MatRequired = 1,
    BeginnerFriendly = 2,
    HighIntensity = 4,
    EquipmentProvided = 8
}
