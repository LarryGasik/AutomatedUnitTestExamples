using IceCreamShopCalculator.Enum;

namespace IceCreamShopCalculator.Rules
{
    public static class IceCreamRules
    {
        public const decimal PintPrice = 8.00m;
        public const decimal SeasonalPintPrice = 9.00m;
        public const decimal ScoopPrice = 3.00m;
        public const decimal ConePrice = 1.00m;
        public const decimal SeasonalScoopSurcharge = 0.25m;
        public const decimal TaxRate = 0.08m;
        public const int MaxBowlScoops = 3;
        public const int MaxBowlToppings = 3;

        public static readonly HashSet<Flavor> SeasonalFlavors =
        [
            Flavor.Pumpkin,
            Flavor.Peppermint
        ];

        public static readonly HashSet<Flavor> PintUnavailableFlavors =
        [
            Flavor.Pumpkin,
            Flavor.Peppermint
        ];

        public static bool IsSeasonal(Flavor flavor) => SeasonalFlavors.Contains(flavor);

        public static bool IsAvailableAsPint(Flavor flavor) => !PintUnavailableFlavors.Contains(flavor);
    }
}
