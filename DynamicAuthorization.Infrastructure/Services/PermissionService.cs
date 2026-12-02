using DynamicAuthorization.Application.Abstractions;
using DynamicAuthorization.Infrastructure.Presistence;
using Microsoft.EntityFrameworkCore;

namespace DynamicAuthorization.Infrastructure.Services
    {
    public class PermissionService(ApplicationDbContext context) : IPermissionService
        {
        public async Task<IReadOnlySet<string>> GetPermissionsAsync(Guid userId, CancellationToken cancellationToken = default)
            {
            var permissions = await context.UserRoles
    .Where(ur => ur.UserId == userId)
    .Join(
        context.RolePermissions,
        ur => ur.RoleId,
        rp => rp.RoleId,
        (ur, rp) => rp.PermissionId)
    .Join(
        context.Permissions,
        permissionId => permissionId,
        p => p.Id,
        (permissionId, p) => p)
    .Where(p => p.IsActive)
    .Select(p => p.Name)
    .Distinct()
    .ToListAsync();
            return permissions.ToHashSet(StringComparer.OrdinalIgnoreCase);
            }
        }
    }
