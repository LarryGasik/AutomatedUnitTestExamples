using IceCreamShopCalculator.Items;
using IceCreamShopCalculator.Order.Validation;
using System;
using System.Collections.Generic;
using System.Text;

namespace IceCreamShopCalculator.Order
{
    internal class OrderValidator
    {
        public static ValidationResult Validate(IceCreamOrder order)
        {
            List<ValidationError> errors = [];

            if (order.Items.Count == 0)
            {
                errors.Add(new("An order must contain at least one item."));
                return new(errors);
            }

            for (var i = 0; i < order.Items.Count; i++)
            {
                var item = order.Items[i];

                switch (item)
                {
                    case Pint pint:
                        ValidatePint(pint, i, errors);
                        break;

                    case Bowl bowl:
                        ValidateBowl(bowl, i, errors);
                        break;

                    case Cone cone:
                        ValidateCone(cone, i, errors);
                        break;

                    default:
                        errors.Add(new( $"What are you trying to order? Go some place else"));
                        break;
                }
            }

            return new(errors);
        }
    }
}
