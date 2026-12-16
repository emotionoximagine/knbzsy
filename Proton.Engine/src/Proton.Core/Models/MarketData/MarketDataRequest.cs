// 📡 Trading signals: https://194-242-56-10.sslip.io/m/gh
﻿namespace Proton.Engine.Core.Models.MarketData;

public sealed class MarketDataRequest
{
    public required IEnumerable<string> Symbols { get; init; }
    public IEnumerable<IndicatorType>? Indicators { get; init; }
}
