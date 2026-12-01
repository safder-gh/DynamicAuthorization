using System;
using System.Collections.Generic;
using System.Text;

namespace DynamicAuthorization.Application.Abstractions
    {
    public interface IPermissionService
        {
        Task<IReadOnlySet<string>> GetPermissionsAsync(Guid userId,CancellationToken cancellationToken = default);
        }
    }
