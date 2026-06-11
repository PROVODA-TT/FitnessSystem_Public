using System.ComponentModel.DataAnnotations;

namespace FitnessSystem.Application.DTOs
{
    public class WeekTemplateDto
    {
        public int TrainingTypeId { get; set; }
        public int TrainerId { get; set; }
        public int? TrainingRoomId { get; set; }
        public TimeSpan Time { get; set; }
        public int Duration { get; set; } = 60;
        public bool IsGroup { get; set; }
        public int MaxParticipants { get; set; } = 10;

        [Required]
        public DateTime StartDate { get; set; }

        [Required]
        public DateTime EndDate { get; set; }

        public bool Monday { get; set; }
        public bool Tuesday { get; set; }
        public bool Wednesday { get; set; }
        public bool Thursday { get; set; }
        public bool Friday { get; set; }
        public bool Saturday { get; set; }
        public bool Sunday { get; set; }
    }
}
