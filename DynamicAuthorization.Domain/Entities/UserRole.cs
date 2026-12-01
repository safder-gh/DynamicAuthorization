using System;
using System.Collections.Generic;
using System.Text;

namespace DynamicAuthorization.Domain.Entities
    {
    public sealed class UserRole
        {
        public Guid UserId { get; private set; }
        public Guid RoleId { get; private set; }
        public DateTimeOffset CreatedAt { get; private set; } = DateTimeOffset.UtcNow;
        private UserRole()
            {
            this.CreatedAt = DateTimeOffset.UtcNow;
            }
        public UserRole(Guid userId, Guid roleId)
            {
            if (userId == Guid.Empty)
                {
                throw new ArgumentException("User ID cannot be empty.", nameof(userId));
                }
            if (roleId == Guid.Empty)
                {
                throw new ArgumentException("Role ID cannot be empty.", nameof(roleId));
                }
            this.UserId = userId;
            this.RoleId = roleId;
            }
        }
    }
