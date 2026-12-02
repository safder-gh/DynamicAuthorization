using DynamicAuthorization.Api.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;

namespace DynamicAuthorization.Api.Authorization
    {
    public class PermissionAuthorizationPolicyProvider(IOptions<AuthorizationOptions> options):DefaultAuthorizationPolicyProvider(options)
        {
        
        public override Task<AuthorizationPolicy?> GetPolicyAsync(string policyName)
            {
            if(!policyName.StartsWith(Constants.POLICY_PREFIX, StringComparison.OrdinalIgnoreCase)){
                return base.GetPolicyAsync(policyName);
                }
             var permissionName = policyName[Constants.POLICY_PREFIX.Length..];
            if(string.IsNullOrWhiteSpace(permissionName))
                {
                return Task.FromResult<AuthorizationPolicy?>(null);
                }
            var policy = new AuthorizationPolicyBuilder()
                .RequireAuthenticatedUser()
                .AddRequirements(new PermissionRequirement(permissionName))
                .Build();
            return Task.FromResult<AuthorizationPolicy?>(policy);   
            }
        }
    }
