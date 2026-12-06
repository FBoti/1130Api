namespace GymApi.Models.DTOs
{
    // Meglévő óra módosításakor a kérés törzse
    public class UpdateLessonDto
    {
        public string? Name { get; set; }

        public string? Trainer { get; set; }

        public int DurationMinutes { get; set; }

        public int Level { get; set; }
    }
}
