namespace DynamicAuthorization.Domain.Entities
    {
    public sealed class User: BaseEntity
        {
        public string Email { get; private set; }
        private User()
            {
            this.Email = string.Empty;
            }   
        public User(string email)
            {
            if(string.IsNullOrWhiteSpace(email))
                {
                throw new ArgumentException("Email cannot be null or empty.", nameof(email));
                }
            this.Email = email.Trim();
            }
        }
    }
