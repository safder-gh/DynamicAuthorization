
using DynamicAuthorization.Domain.Entities;
using DynamicAuthorization.Infrastructure.Presistence;
using Microsoft.EntityFrameworkCore;

namespace DynamicAuthorization.Infrastructure.Persistence.Seed;

public static class DatabaseSeeder
    {
    public static async Task SeedAsync(
        ApplicationDbContext context,
        CancellationToken cancellationToken = default)
        {
        // 1. Seed Roles
        var roles = await context.Roles.ToListAsync(cancellationToken);

        var adminRole = roles.FirstOrDefault(x => x.Name == "Admin");

        if (adminRole is null)
            {
            adminRole = new Role("Admin", "System administrator");
            context.Roles.Add(adminRole);
            }

        var userRole = roles.FirstOrDefault(x => x.Name == "User");

        if (userRole is null)
            {
            userRole = new Role("User", "Standard application user");
            context.Roles.Add(userRole);
            }

        // 2. Seed Permissions
        var permissionDefinitions = new[]
        {
            new Permission("Users.Read", "View users"),
            new Permission("Users.Create", "Create users"),
            new Permission("Users.Update", "Update users"),
            new Permission("Users.Delete", "Delete users"),

            new Permission("Roles.Read", "View roles"),
            new Permission("Roles.Create", "Create roles"),
            new Permission("Roles.Update", "Update roles"),
            new Permission("Roles.Delete", "Delete roles"),

            new Permission("Permissions.Read", "View permissions"),
            new Permission("Permissions.Create", "Create permissions"),
            new Permission("Permissions.Update", "Update permissions"),
            new Permission("Permissions.Delete", "Delete permissions")
        };

        var existingPermissions =
            await context.Permissions.ToListAsync(cancellationToken);

        var permissionsByName = existingPermissions
            .ToDictionary(x => x.Name);

        foreach (var permission in permissionDefinitions)
            {
            if (!permissionsByName.ContainsKey(permission.Name))
                {
                context.Permissions.Add(permission);
                permissionsByName.Add(permission.Name, permission);
                }
            }

        // Save roles and permissions first.
        await context.SaveChangesAsync(cancellationToken);

        // 3. Configure role-permission assignments
        var adminPermissions = permissionsByName.Values.ToList();

        var userPermissions = new[]
        {
            permissionsByName["Users.Read"],
            permissionsByName["Roles.Read"],
            permissionsByName["Permissions.Read"]
        };

        // 4. Get existing mappings
        var existingMappings =
            await context.RolePermissions.ToListAsync(cancellationToken);

        var existingPairs = existingMappings
            .Select(x => (x.RoleId, x.PermissionId))
            .ToHashSet();

        // 5. Assign all permissions to Admin
        foreach (var permission in adminPermissions)
            {
            var key = (adminRole.Id, permission.Id);

            if (existingPairs.Add(key))
                {
                context.RolePermissions.Add(
                    new RolePermission(adminRole.Id, permission.Id));
                }
            }

        // 6. Assign read-only permissions to User
        foreach (var permission in userPermissions)
            {
            var key = (userRole.Id, permission.Id);

            if (existingPairs.Add(key))
                {
                context.RolePermissions.Add(
                    new RolePermission(userRole.Id, permission.Id));
                }
            }

        await context.SaveChangesAsync(cancellationToken);
        }
    }
