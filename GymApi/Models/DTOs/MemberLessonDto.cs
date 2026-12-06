using System;

namespace GymApi.Models.DTOs
{
    // Tag és óra összerendelésének (vagy törlésének) kérés törzse
    public class MemberLessonDto
    {
        public Guid MemberId { get; set; }

        public Guid LessonId { get; set; }
    }
}
