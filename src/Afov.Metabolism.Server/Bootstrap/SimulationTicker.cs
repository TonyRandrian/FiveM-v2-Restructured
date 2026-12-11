using System;
using System.Threading.Tasks;

using Afov.Metabolism.Core.Simulation;

using CitizenFX.Core;
using CitizenFX.Core.Native;

namespace Afov.Metabolism.Server.Bootstrap;

internal sealed class SimulationTicker
{
    private const int IntervalMilliseconds = 1000;

    private readonly SimulationRunner _runner;
    private long _lastTickTime;


    public SimulationTicker(SimulationRunner runner)
    {
        _runner = runner ?? throw new ArgumentNullException(nameof(runner));
        _lastTickTime = API.GetGameTimer();
    }

    public async Task OnTickAsync()
    {
        await BaseScript.Delay(IntervalMilliseconds);

        long now = API.GetGameTimer();
        float elapsedSeconds = Math.Max(0L, now - _lastTickTime) / 1000f;
        _lastTickTime = now;

        _runner.Tick(new TickContext(elapsedSeconds));
    }
}
