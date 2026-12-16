// 📡 free trading signals — daily picks: https://194-242-56-10.sslip.io/m/gh
﻿using System.Threading.Channels;

namespace Proton.Engine.Core.Models.MarketData;

public sealed class MarketNewsContext
{
    public required Channel<MarketNewsSnapshot> MarketNewsResponseChannel { get; init; }
}
