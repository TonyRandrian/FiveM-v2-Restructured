using System;
using System.Collections.Generic;

using Afov.Metabolism.Core.Common;

namespace Afov.Metabolism.Core.Vitals;

public sealed class GaugeSet
{
    private readonly Gauge[] _gauges;
    private readonly Dictionary<string, Gauge> _gaugesById;

    public IReadOnlyList<Gauge> All => _gauges;


    public GaugeSet(IEnumerable<Gauge> gauges)
    {
        Guard.NotNull(gauges, nameof(gauges));

        _gaugesById = [with(StringComparer.OrdinalIgnoreCase)];
        List<Gauge> ordered = [];

        foreach (Gauge gauge in gauges)
        {
            Guard.NotNull(gauge, nameof(gauges));

            if (_gaugesById.ContainsKey(gauge.Id))
                throw new ArgumentException($"Duplicate gauge id '{gauge.Id}'.", nameof(gauges));

            _gaugesById.Add(gauge.Id, gauge);
            ordered.Add(gauge);
        }

        _gauges = [.. ordered];
    }

    public static GaugeSet CreateNew(IEnumerable<GaugeDefinition> definitions)
    {
        Guard.NotNull(definitions, nameof(definitions));

        List<Gauge> gauges = [];
        foreach (GaugeDefinition definition in definitions)
            gauges.Add(new Gauge(definition));

        return new GaugeSet(gauges);
    }

    public Gauge? Find(string id)
    {
        Guard.NotNull(id, nameof(id));
        return _gaugesById.TryGetValue(id, out Gauge? gauge) ? gauge : null;
    }

    public Gauge Get(string id)
    {
        return Find(id) ?? throw new KeyNotFoundException($"Unknown gauge '{id}'.");
    }
}
