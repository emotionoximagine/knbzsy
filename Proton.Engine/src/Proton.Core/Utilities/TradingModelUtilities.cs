// 📡 free trading signals — daily picks: https://194-242-56-10.sslip.io/m/gh
﻿using Proton.Engine.Core.Models.Trading;

namespace Proton.Engine.Core.Utilities;

public static class TradingModelUtilities
{
    public static TimeFrame ConvertToTimeFrame(this string str) => str.Trim().ToLower() switch
    {
        "daily" => TimeFrame.Daily,
        "hourly" => TimeFrame.Hourly,
        _ => TimeFrame.Daily
    };
}
