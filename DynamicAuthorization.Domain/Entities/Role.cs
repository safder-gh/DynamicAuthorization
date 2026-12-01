using System;
using System.Collections.Generic;
using System.Text;

namespace DynamicAuthorization.Domain.Entities
    {
    public sealed class Role:BaseEntity
        {
        public string Name { get; private set; }
        public string Description { get; private set; }
        private Role()
            {
            this.Name = string.Empty;
            this.Description = string.Empty;
            }
        public Role(string name, string description)
            {
            if(string.IsNullOrWhiteSpace(name))
                {
                throw new ArgumentException("Role name cannot be null or empty.", nameof(name));
                }
            this.Id = Guid.NewGuid();
            this.Name = name.Trim();
            this.Description = description?.Trim() ?? string.Empty;
            }
        }
    }
