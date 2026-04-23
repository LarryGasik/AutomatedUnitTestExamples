using IceCreamShopCalculator.Enum;

namespace IceCreamShopCalculator.Items;

public sealed record Pint(Flavor Flavor) : OrderItem;
