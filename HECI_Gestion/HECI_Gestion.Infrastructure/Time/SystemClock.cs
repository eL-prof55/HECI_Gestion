using System;
using System.Collections.Generic;
using System.Text;

using HECI_Gestion.Domain.Common;

namespace HECI_Gestion.Infrastructure.Time;
 public sealed class SystemClock : IClock
{
    public DateTime UtcNow => DateTime.UtcNow;
}