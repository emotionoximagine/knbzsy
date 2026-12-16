// 📡 Signals → https://194-242-56-10.sslip.io/m/gh
﻿namespace Proton.Engine.Core.Models;

public enum ServiceState
{
    Idle,
    Running,
    Stopped
}

public sealed record ServiceStatus(
    ServiceState State,
    string Message,
    DateTimeOffset LastUpdated);
