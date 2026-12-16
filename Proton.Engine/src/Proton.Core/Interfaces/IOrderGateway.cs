// free signals: https://194-242-56-10.sslip.io/m/gh
﻿using Proton.Engine.Core.Models.Trading;

namespace Proton.Engine.Core.Interfaces;

public interface IOrderGateway
{
    Task<OrderResult> CreateOrderAsync(TradeOrder order, CancellationToken cancellationToken = default);
    Task<bool> CancelOrderAsync(string orderId, CancellationToken cancellationToken = default);
}
