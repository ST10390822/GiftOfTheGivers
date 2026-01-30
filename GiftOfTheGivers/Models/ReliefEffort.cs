using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GiftOfTheGivers.Models
{
    [Table("ReliefEffort")]
    public class ReliefEffort
    {
        [Key]
        [Column("relief_id")]
        public int ReliefId { get; set; }

        [Required]
        [Column("disaster_id")]
        public int DisasterId { get; set; }

        [Required]
        [MaxLength(255)]
        [Column("title")]
        public string Title { get; set; } = null!;

        // SQL TIME -> TimeSpan
        [Required]
        [Column("time")]
        public TimeSpan Time { get; set; }

        [Required]
        [Column("date", TypeName = "date")]
        public DateTime Date { get; set; }

        // Navigation
        [ForeignKey(nameof(DisasterId))]
        public DisasterReport? DisasterReport { get; set; }
    }
}
