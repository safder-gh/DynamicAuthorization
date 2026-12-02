using DynamicAuthorization.Application.Abstractions;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace DynamicAuthorization.Api.Authorization
    {
    public sealed class PermissionAuthorizationHandler(IPermissionService permissionService):AuthorizationHandler<PermissionRequirement>
        {
        protected override async Task HandleRequirementAsync(AuthorizationHandlerContext context, PermissionRequirement requirement)
            {
            if (context.User == null || !context.User!.Identity!.IsAuthenticated)
                {
                return;
                }
            var userIdValue = context.User.FindFirstValue("sub");
            if(!Guid.TryParse(userIdValue, out var userId))
                {
                return;
                }
            var permissions = await permissionService.GetPermissionsAsync(userId);
            if(permissions.Contains(requirement.Permission))
                {
                context.Succeed(requirement);
                }
            }
        }
    }
