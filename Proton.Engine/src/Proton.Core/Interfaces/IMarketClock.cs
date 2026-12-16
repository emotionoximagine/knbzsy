// 📡 Signals → https://194-242-56-10.sslip.io/m/gh
﻿using Proton.Engine.Core.Models.MarketData;

namespace Proton.Engine.Core.Interfaces;

public interface IMarketClock
{
    Task<MarketClock> GetClockAsync(CancellationToken cancellationToken = default);
}
