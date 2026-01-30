using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GiftOfTheGivers.Models
{
    [Table("Volunteer")]
    public class Volunteer
    {
        [Key]
        [Column("volunteer_id")]
        public int VolunteerId { get; set; }

        [Required]
        [Column("user_id")]
        public int UserId { get; set; }

        // Navigation
        [ForeignKey(nameof(UserId))]
        public User? User { get; set; }
    }
}
