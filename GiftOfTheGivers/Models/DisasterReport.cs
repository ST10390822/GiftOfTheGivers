using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GiftOfTheGivers.Models
{
    
        [Table("DisasterReport")]
        public class DisasterReport
        {
            [Key]
            [Column("disaster_id")]
            public int DisasterId { get; set; }

            [Required]
            [Column("user_id")]
            public int UserId { get; set; }

            [Required]
            [MaxLength(255)]
            [Column("title")]
            public string Title { get; set; } = null!;

            [Required]
            [MaxLength(255)]
            [Column("location")]
            public string Location { get; set; } = null!;

            [Required]
            [Column("date", TypeName = "date")]
            public DateTime Date { get; set; }

            // Navigation
            [ForeignKey(nameof(UserId))]
            public User? User { get; set; }

            public ICollection<ReliefEffort> ReliefEfforts { get; set; } = new List<ReliefEffort>();
        }
    }

