using System;
using System.Collections.Generic;
using System.Text;

namespace SupportHive.Tickets.Domain.Common;

public abstract class Entity<TId>
{
    public TId Id { get; protected set; } = default!;
}
