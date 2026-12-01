
using System.ComponentModel.DataAnnotations;

namespace CourtOnlineWeek5.DTOs.JudgeDTO
{
    public class UpdateJudgeDto
    {
        [Required]
        public string Id { get; set; } = null!;

        [Required]
        [StringLength(200)]
        public string? Name { get; set; }

        public string? Title { get; set; }

        [Required]
        public int CourtId { get; set; }

        public string? Email { get; set; }
        public string? Phone { get; set; }
        public DateOnly? AppointmentDate { get; set; }
        public bool? IsActive { get; set; }
    }
    public class CreateJudgeDto
    {
        [Required]
        public string Id { get; set; } = null!;

        [Required]
        [StringLength(200)]
        public string? Name { get; set; }

        public string? Title { get; set; }

        [Required]
        public int CourtId { get; set; }

        public string? Email { get; set; }
        public string? Phone { get; set; }
        public DateOnly? AppointmentDate { get; set; }
        public bool? IsActive { get; set; }
    }
    public class JudgeDetailsDto
    {
        public string Id { get; set; } = null!;
        public string? Name { get; set; }
        public string? Title { get; set; }
        public int? CourtId { get; set; }
        public string? CourtName { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public DateOnly? AppointmentDate { get; set; }
        public bool? IsActive { get; set; }

        public JudgeCourtDto? Court { get; set; }

        public List<JudgeCourtCaseDto> CourtCases { get; set; } = new();
    }
    public class JudgeDto
    {
        public string Id { get; set; } = null!;
        public string? Name { get; set; }
        public string? Title { get; set; }

        public int CourtId { get; set; }

        // Relationship
        public string? CourtName { get; set; }

        public string? Email { get; set; }
        public string? Phone { get; set; }
        public DateOnly? AppointmentDate { get; set; }
        public bool? IsActive { get; set; }
    }
    public class JudgeCourtDto
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Location { get; set; }
        public string? CourtCode { get; set; }
        public string? CourtLevel { get; set; }
        public string? Province { get; set; }
    }

    public class JudgeCourtCaseDto
    {
        public int Id { get; set; }
        public int OriginalCaseId { get; set; }
        public string? CaseNumber { get; set; }
        public string? Status { get; set; }
    }
}
