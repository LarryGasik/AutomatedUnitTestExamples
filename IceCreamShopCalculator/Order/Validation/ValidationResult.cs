namespace IceCreamShopCalculator.Order.Validation;

public record ValidationResult(IReadOnlyList<ValidationError> Errors)
{
    public bool IsValid => !Errors.Any();

    //Todo: Review this
    public static ValidationResult Valid() => new([]);
}