using System;

using Afov.Metabolism.Core.Common;

namespace Afov.Metabolism.Core.Vitals;

public sealed class GaugeDefinition
{
    public string Id { get; }
    public float Min { get; }
    public float Max { get; }
    public float InitialValue { get; }
    public float? LowerCriticalThreshold { get; }
    public float? UpperCriticalThreshold { get; }


    public GaugeDefinition(
        string id,
        float min,
        float max,
        float initialValue,
        float? lowerCriticalThreshold = null,
        float? upperCriticalThreshold = null)
    {
        Id = Guard.NotBlank(id, nameof(id));
        Min = Guard.Finite(min, nameof(min));
        Max = Guard.Finite(max, nameof(max));
        InitialValue = Guard.Finite(initialValue, nameof(initialValue));
        LowerCriticalThreshold = lowerCriticalThreshold;
        UpperCriticalThreshold = upperCriticalThreshold;

        if (Min >= Max)
            throw new ArgumentException($"Gauge '{Id}': min ({Min}) must be lower than max ({Max}).");

        EnsureWithinBounds(InitialValue, nameof(initialValue));

        if (LowerCriticalThreshold.HasValue)
            EnsureWithinBounds(LowerCriticalThreshold.Value, nameof(lowerCriticalThreshold));

        if (UpperCriticalThreshold.HasValue)
            EnsureWithinBounds(UpperCriticalThreshold.Value, nameof(upperCriticalThreshold));

        if (LowerCriticalThreshold.HasValue
            && UpperCriticalThreshold.HasValue
            && LowerCriticalThreshold.Value >= UpperCriticalThreshold.Value)
            throw new ArgumentException(
                $"Gauge '{Id}': lower critical threshold ({LowerCriticalThreshold}) " +
                $"must be lower than upper critical threshold ({UpperCriticalThreshold}).");
    }

    public GaugeState ResolveState(float value)
    {
        if (value <= Min)
            return GaugeState.Depleted;

        if (LowerCriticalThreshold.HasValue && value <= LowerCriticalThreshold.Value)
            return GaugeState.Critical;

        if (UpperCriticalThreshold.HasValue && value >= UpperCriticalThreshold.Value)
            return GaugeState.Critical;

        return GaugeState.Healthy;
    }

    private void EnsureWithinBounds(float value, string paramName)
    {
        if (!(value >= Min) || !(value <= Max))
            throw new ArgumentOutOfRangeException(
                paramName, value, $"Gauge '{Id}': value must be between {Min} and {Max}.");
    }
}
