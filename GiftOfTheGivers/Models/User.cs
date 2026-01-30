using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GiftOfTheGivers.Models
{
    public class User
    {
        [Key]
        [Column("user_id")]
        public int UserId { get; set; }

        [Required]
        [MaxLength(100)]
        [Column("firstName")]
        public string FirstName { get; set; } = null!;

        [Required]
        [MaxLength(100)]
        [Column("lastName")]
        public string LastName { get; set; } = null!;

        [Required]
        [MaxLength(255)]
        [EmailAddress]
        [Column("emailAddress")]
        public string EmailAddress { get; set; } = null!;

        [Required]
        [MaxLength(255)]
        [Column("passwordHash")]
        public string PasswordHash { get; set; } = null!;

        // Navigation properties
        public ICollection<DisasterReport> DisasterReports { get; set; } = new List<DisasterReport>();
        public ICollection<Donation> Donations { get; set; } = new List<Donation>();

    }
}
