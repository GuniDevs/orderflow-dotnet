using OrderFlow.Domain.Common;

namespace OrderFlow.Domain.Customers;

public enum LoyaltyTier { Standard, Silver, Gold }

public sealed class Customer
{
    public Guid Id { get; }
    public string Email { get; }
    public string Name { get; }
    public LoyaltyTier Tier { get; private set; }

    public Customer(Guid id, string email, string name, LoyaltyTier tier = LoyaltyTier.Standard)
    {
        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
            throw new DomainException("email", "A valid email address is required.");
        if (string.IsNullOrWhiteSpace(name)) throw new DomainException("name", "Name is required.");
        Id = id;
        Email = email.Trim().ToLowerInvariant();
        Name = name.Trim();
        Tier = tier;
    }

    /// <summary>Moves the customer up a tier from lifetime spend. A tier is never lowered.</summary>
    public void Promote(decimal lifetimeSpend)
    {
        var earned = lifetimeSpend >= 5000m ? LoyaltyTier.Gold
            : lifetimeSpend >= 1000m ? LoyaltyTier.Silver
            : LoyaltyTier.Standard;
        if (earned > Tier) Tier = earned;
    }
}
