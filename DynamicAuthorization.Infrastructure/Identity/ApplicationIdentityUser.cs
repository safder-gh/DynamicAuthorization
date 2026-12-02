using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Text;

namespace DynamicAuthorization.Infrastructure.Identity
    {
    public sealed class ApplicationIdentityUser:IdentityUser<Guid>
        {
        }
    }
