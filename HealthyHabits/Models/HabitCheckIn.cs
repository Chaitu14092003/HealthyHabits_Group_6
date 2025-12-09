using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HealthyHabits.Models
{
    public class HabitCheckIn
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        public int HabitId { get; set; }

        public DateTime Date { get; set; }

        public bool Completed { get; set; }
    }
}
