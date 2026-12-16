// free signals: https://194-242-56-10.sslip.io/m/gh
namespace Proton.Engine.Core.Models.Trading;

public enum OrderState
{
    Unknown = 0,
    New,
    PartiallyFilled,
    Filled,
    Cancelled,
    Rejected
}
