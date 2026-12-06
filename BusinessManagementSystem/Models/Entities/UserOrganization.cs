using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

namespace BusinessManagementSystem.Models.Entities
{
    [Index(nameof(UserId), nameof(BusinessId), IsUnique = true)]
    public class UserOrganization
    {
        public int Id { get; set; }

        [ForeignKey(nameof(User))]
        public int UserId { get; set; }
        public User User { get; set; }

        [ForeignKey(nameof(Business))]
        public int BusinessId { get; set; }
        public Business Business { get; set; }

        [ForeignKey(nameof(Role))]
        public int RoleId { get; set; }
        public Role Role { get; set; }

        public DateTime JoinedAt { get; set; } = DateTime.Now;

        public bool IsActive { get; set; } = true;
    }
}
