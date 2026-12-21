using Microsoft.AspNetCore.Identity;

namespace Zayyen.Core.Entity.Identity
{
    public class User : IdentityUser
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string? ProfilePhoto { get; set; }
        public bool IsBanned { get; set; }
        public bool IsDeleted { get; set; } = false;
        public DateTime BirthDate { get; set; }
        public enGender Gender { get; set; }
        public ICollection<Order> orders { get; set; } = new List<Order>();
        public List<UserRefreshToken>? RefreshTokens { get; set; }
        public Cart Cart { get; set; } = null!;
        public string? ResetPasswordCode { get; set; }
        public DateTime? ResetPasswordCodeExpiry { get; set; }
        public string FullName => FirstName + " " + LastName;

        public ICollection<Complaint> ComplaintsAsCustomer { get; set; } = new List<Complaint>();

        public ICollection<Complaint> ComplaintsAsStoreOwner { get; set; } = new List<Complaint>();

        public ICollection<Message> Messages { get; set; } = new List<Message>();

        public ICollection<Store> Stores { get; set; } = new List<Store>();

        public ICollection<Comment> Comments { get; set; } = new List<Comment>();

        public ICollection<StoreFollower> StoreFollowers { get; set; } = new List<StoreFollower>();

        public ICollection<Rating> Ratings { get; set; } = new List<Rating>();

        public ICollection<Order> DriverOrders { get; set; } = new List<Order>();
    }
}
