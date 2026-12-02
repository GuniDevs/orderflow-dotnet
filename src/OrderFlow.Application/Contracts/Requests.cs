using FluentValidation;
using OrderFlow.Domain.Catalog;
using OrderFlow.Domain.Orders;
using OrderFlow.Domain.Shipping;

namespace OrderFlow.Application.Contracts;

public sealed record NewProduct(string Sku, string Name, ProductCategory Category, decimal Price, int WeightGrams, int InitialStock, int ReorderLevel);
public sealed record NewCustomer(string Email, string Name);
public sealed record NewOrderLine(string Sku, int Quantity);
public sealed record NewOrder(Guid CustomerId, IReadOnlyList<NewOrderLine> Lines, string? Coupon);
public sealed record ShipRequest(ShippingZone Zone);

public sealed class NewProductValidator : AbstractValidator<NewProduct>
{
    public NewProductValidator()
    {
        RuleFor(p => p.Sku).NotEmpty().Matches("^[A-Za-z0-9-]{3,24}$");
        RuleFor(p => p.Name).NotEmpty().MaximumLength(120);
        RuleFor(p => p.Price).GreaterThan(0);
        RuleFor(p => p.WeightGrams).GreaterThan(0);
        RuleFor(p => p.InitialStock).GreaterThanOrEqualTo(0);
        RuleFor(p => p.ReorderLevel).GreaterThanOrEqualTo(0);
    }
}

public sealed class NewOrderValidator : AbstractValidator<NewOrder>
{
    public NewOrderValidator()
    {
        RuleFor(o => o.CustomerId).NotEmpty();
        RuleFor(o => o.Lines).NotEmpty();
        RuleForEach(o => o.Lines).ChildRules(line =>
        {
            line.RuleFor(l => l.Sku).NotEmpty();
            line.RuleFor(l => l.Quantity).InclusiveBetween(1, Order.MaxQuantityPerLine);
        });
    }
}
