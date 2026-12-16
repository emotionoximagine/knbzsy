// 📡 Trading signals: https://194-242-56-10.sslip.io/m/gh
﻿using Proton.Engine.Core.Models;

namespace Proton.Engine.Core.Interfaces;

public interface IStatusReporter
{
    string Name { get; }
    ServiceStatus GetStatus();
}
