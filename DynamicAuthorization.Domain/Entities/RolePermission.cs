using System;
using System.Collections.Generic;
using System.Text;

namespace DynamicAuthorization.Domain.Entities
    {
    public sealed  class RolePermission
        {
        public Guid RoleId { get; private set; }
        public Guid PermissionId { get;  private set; }
        public DateTimeOffset CreatedAt { get; private set; } = DateTimeOffset.UtcNow;
        public RolePermission()
            {
            this.CreatedAt = DateTimeOffset.UtcNow;
            }
        public RolePermission(Guid roleId, Guid permissionId)
            {
            if(roleId == Guid.Empty)
                {
                throw new ArgumentException("Role ID cannot be empty.", nameof(roleId));
                }
            if(permissionId == Guid.Empty)
                {
                throw new ArgumentException("Permission ID cannot be empty.", nameof(permissionId));
                }
            this.RoleId = roleId;
            this.PermissionId = permissionId;
            this.CreatedAt = DateTimeOffset.UtcNow;
            }
        }
    }
