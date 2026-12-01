using System;
using System.Collections.Generic;
using System.Text;

namespace DynamicAuthorization.Domain.Entities
    {
    public abstract class BaseEntity
        {
        public Guid Id { get; set; } = Guid.NewGuid();
        public DateTimeOffset CreatedAt { get; set; }= DateTimeOffset.UtcNow;
        public DateTimeOffset UpdatedAt { get; set; }= DateTimeOffset.UtcNow;
        public bool IsActive { get; set; } = true;
        public void Activate()
            {
            this.IsActive = true;
            this.UpdatedAt = DateTimeOffset.UtcNow;
            }
        public void Deactivate()
            {
            this.IsActive = false;
            this.UpdatedAt = DateTimeOffset.UtcNow;
            }
        }
    }
