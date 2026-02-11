using System;

[Serializable]
public class Condition
{
    public bool isFlat;
    public StatID statID;
    public float value;
    public float duration;
    public Condition(Condition condition)
    {
        isFlat = condition.isFlat;
        statID = condition.statID;
        value = condition.value;
        duration = condition.duration;
    }
    public Condition(bool IsFlat, StatID ID, float Value, float Duration)
    {
        isFlat = IsFlat;
        statID = ID;
        value = Value;
        duration = Duration;
    }
}