using System;
using System.Collections.Generic;
using System.Text;

namespace SupportHive.Tickets.Domain.Common;

public class ValueObject
{
    public override bool Equals(object? obj)
    {
        if (obj is null || obj.GetType() != GetType())
        {
            return false;
        }
        return base.Equals(obj);
    }
}
