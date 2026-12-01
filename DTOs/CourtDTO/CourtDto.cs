
using CourtOnlineWeek5.DTOs.CourtCaseDTO;
using System.ComponentModel.DataAnnotations;

namespace CourtOnlineWeek5.DTOs.CourtDTO
{
    // Detailed court response, including its relationships
    public class CourtDetailsDto
    {
        public CourtDto? Court { get; set; }

        public List<CourtJudgeDto> Judges { get; set; } = new();

        public List<CourtCaseSummaryDto> CourtCases { get; set; } = new();
    }
    public class UpdateCourtDto
    {
        [Required]
        [StringLength(200)]
        public string? Name { get; set; }

        public string? Location { get; set; }
        public string? CourtCode { get; set; }
        public string? CourtLevel { get; set; }
        public string? Province { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? Address { get; set; }
        public bool? IsActive { get; set; }
    }
    public class CreateCourtDto
    {
        [Required]
        [StringLength(200)]
        public string? Name { get; set; }

        public string? Location { get; set; }
        public string? CourtCode { get; set; }
        public string? CourtLevel { get; set; }
        public string? Province { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? Address { get; set; }
        public bool? IsActive { get; set; }
    }
    public class CourtDto
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Location { get; set; }
        public string? CourtCode { get; set; }
        public string? CourtLevel { get; set; }
        public string? Province { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? Address { get; set; }
        public bool? IsActive { get; set; }
        public DateTime? CreatedAt { get; set; }

        // Relationships
        public int JudgeCount { get; set; }
        public int CourtCaseCount { get; set; }
    }

    // Judges assigned to a court
    public class CourtJudgeDto
    {
        public string Id { get; set; } = null!;

        public string? Name { get; set; }

        public bool IsActive { get; set; }
    }

    // Court cases assigned to a court
    public class CourtCaseSummaryDto
    {
        public int Id { get; set; }

        public int OriginalCaseId { get; set; }

        public string? CaseNumber { get; set; }

        public string? Status { get; set; }
    }
}
