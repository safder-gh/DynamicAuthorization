using System;
using System.Collections.Generic;
using System.Text;

namespace DynamicAuthorization.Domain.Entities
    {
    public sealed class Permission:BaseEntity
        {
        public string Name { get; private set; }
        public string Description { get; private set; }
        private Permission()
            {
            this.Name = string.Empty;
            this.Description = string.Empty;
            }
        public Permission(string name, string description)
            {
            if(string.IsNullOrWhiteSpace(name))
                {
                throw new ArgumentException("Permission name cannot be null or empty.", nameof(name));
                }
            this.Id = Guid.NewGuid();
            this.Name = name.Trim();
            this.Description = description?.Trim() ?? string.Empty;
            }
        }
    }
