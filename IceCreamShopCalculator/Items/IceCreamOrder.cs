using IceCreamShopCalculator.Enum;

namespace IceCreamShopCalculator.Items;

public record IceCreamOrder(IReadOnlyList<OrderItem> Items);
