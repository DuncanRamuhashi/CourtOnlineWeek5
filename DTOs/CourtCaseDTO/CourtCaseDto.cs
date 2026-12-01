
using System.ComponentModel.DataAnnotations;

namespace CourtOnlineWeek5.DTOs.CourtCaseDTO
{
    public class CourtCaseDto
    {
        public int Id { get; set; }
        public int OriginalCaseId { get; set; }

        public string? CaseNumber { get; set; }
        public string? Status { get; set; }

        public int? CourtId { get; set; }
        public string? JudgeId { get; set; }
        public string? ProsecutorId { get; set; }

        // Match the database entity types.
        public DateOnly? FilingDate { get; set; }
        public DateTime? NextHearingDate { get; set; }
        public DateOnly? ClosedDate { get; set; }

        public string? Outcome { get; set; }
        public string? Notes { get; set; }

        public bool IsConfidential { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        public OriginalCaseDto? OriginalCase { get; set; }
        public CourtDto? Court { get; set; }

        public PersonDto? Judge { get; set; }
        public PersonDto? Prosecutor { get; set; }

        public List<ChargeSummaryDto> Charges { get; set; } = new();

        public List<CourtCaseDefendantDto> CourtCaseDefendants { get; set; }
            = new();
    }

    public class OriginalCaseDto
    {
        public int Id { get; set; }
        public string? CaseNumber { get; set; }
        public string? Name { get; set; }
    }

    public class CourtDto
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Location { get; set; }
    }

    public class PersonDto
    {
        public string Id { get; set; } = null!;
        public string? Name { get; set; }
    }

    // Used for the judge dropdown.
    public class JudgeOptionDto
    {
        public string Id { get; set; } = null!;
        public string? Name { get; set; }
    }

    // Used for the prosecutor dropdown.
    public class ProsecutorOptionDto
    {
        public string Id { get; set; } = null!;
        public string? Name { get; set; }
    }

    public class ChargeSummaryDto
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? ChargeCode { get; set; }
        public string? Statute { get; set; }
        public string? Description { get; set; }
        public string? Plea { get; set; }
        public string? Severity { get; set; }
    }

    public class CourtCaseDefendantDto
    {
        public int CourtCaseId { get; set; }
        public string DefendantId { get; set; } = null!;
        public string? Role { get; set; }
        public bool IsPrimary { get; set; }

        public DefendantSummaryDto? Defendant { get; set; }
    }

    public class DefendantSummaryDto
    {
        public string Id { get; set; } = null!;
        public string? Name { get; set; }
    }

    public class CreateCourtCaseDto
    {
        [Required]
        [Range(1, int.MaxValue)]
        public int OriginalCaseId { get; set; }

        [Required]
        [Range(1, int.MaxValue)]
        public int? CourtId { get; set; }

        public string? JudgeId { get; set; }
        public string? ProsecutorId { get; set; }

        [StringLength(100)]
        public string? CaseNumber { get; set; }

        [Required]
        [StringLength(50)]
        public string Status { get; set; } = "Open";

        public DateOnly? FilingDate { get; set; }
        public DateTime? NextHearingDate { get; set; }
        public DateOnly? ClosedDate { get; set; }

        public string? Outcome { get; set; }
        public string? Notes { get; set; }
        public bool IsConfidential { get; set; }
    }

    public class UpdateCourtCaseDto
    {
        [Required]
        [Range(1, int.MaxValue)]
        public int? CourtId { get; set; }

        public string? JudgeId { get; set; }
        public string? ProsecutorId { get; set; }

        [StringLength(100)]
        public string? CaseNumber { get; set; }

        [Required]
        [StringLength(50)]
        public string Status { get; set; } = null!;

        public DateOnly? FilingDate { get; set; }
        public DateTime? NextHearingDate { get; set; }
        public DateOnly? ClosedDate { get; set; }

        public string? Outcome { get; set; }
        public string? Notes { get; set; }
        public bool IsConfidential { get; set; }
    }

    public class AddCourtCaseDefendantDto
    {
        [Required]
        [Range(1, int.MaxValue)]
        public int CourtCaseId { get; set; }

        [Required]
        public string DefendantId { get; set; } = null!;

        [StringLength(100)]
        public string? Role { get; set; }

        public bool IsPrimary { get; set; }
    }

    public class RemoveCourtCaseDefendantDto
    {
        [Required]
        [Range(1, int.MaxValue)]
        public int CourtCaseId { get; set; }

        [Required]
        public string DefendantId { get; set; } = null!;
    }

    public class CourtCaseCreateDataDto
    {
        public OriginalCaseDto? OriginalCase { get; set; }

        public List<CourtDto> Courts { get; set; } = new();

        public List<JudgeOptionDto> Judges { get; set; } = new();

        public List<ProsecutorOptionDto> Prosecutors { get; set; } = new();
    }

    public class CourtCaseActionResultDto
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
    }
}
