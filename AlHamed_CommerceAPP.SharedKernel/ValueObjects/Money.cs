using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlHamed_CommerceAPP.SharedKernel.ValueObjects
{
    public record Money (
        decimal Amount,
        string Currency = "EGP"
     );
}
