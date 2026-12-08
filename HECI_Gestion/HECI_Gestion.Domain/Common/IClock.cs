using System;
using System.Collections.Generic;
using System.Text;

namespace HECI_Gestion.Domain.Common;

public interface IClock
{
    DateTime UtcNow { get; }
}