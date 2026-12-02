using DynamicAuthorization.Api.Common;
using Microsoft.AspNetCore.Authorization;

namespace DynamicAuthorization.Api.Authorization
    {
    public class HasPermissionAttribute : AuthorizeAttribute
        {
        public HasPermissionAttribute(string permission)
            {
            if (string.IsNullOrWhiteSpace(permission))
                {
                throw new ArgumentException("Permission cannot be null or whitespace", nameof(permission));
                }
            Policy = $"{Constants.POLICY_PREFIX}:{permission}";
            }
        }
    }
