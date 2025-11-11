using System;
using System.ComponentModel.DataAnnotations;

namespace RockPaperScissorsWeb.Models
{
    public class GameResult
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string PlayerChoice { get; set; }

        [Required]
        public string ComputerChoice { get; set; }

        [Required]
        public string Result { get; set; }

        public DateTime PlayedAt { get; set; } = DateTime.UtcNow;
    }
}
