using System;
using System.Collections.Generic;
using System.Text;

namespace DynamicAuthorization.Application.Abstractions
    {
    public interface IJwtTokenService
        {
        string GenerateToken(Guid userId, string email);
        }
    }
