namespace GymApi.Models.DTOs
{
    // Új óra létrehozásakor a kérés törzse
    public class NewLessonDto
    {
        public string? Name { get; set; }

        public string? Trainer { get; set; }

        public int DurationMinutes { get; set; }

        public int Level { get; set; }
    }
}
