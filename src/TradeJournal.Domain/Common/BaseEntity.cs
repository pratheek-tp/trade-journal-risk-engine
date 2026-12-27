using System;
using System.Collections.Generic;
using System.Text;

namespace TradeJounal.Domain.Common
{
    public abstract class BaseEntity
    {
        public Guid Id { get; protected set; } = Guid.NewGuid();
        public DateTimeOffset CreatedAtUtc { get; protected set; } = DateTimeOffset.UtcNow;
    }
}
