using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Interfaces
{
    public interface IClock
    {
        DateTime UtcNow { get; }
    }
}
