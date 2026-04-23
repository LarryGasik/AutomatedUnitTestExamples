using IceCreamShopCalculator.Enum;

namespace IceCreamShopCalculator.Items;

public sealed record Bowl(IReadOnlyList<Scoop> Scoops, IReadOnlyList<Topping> Toppings) : OrderItem;
