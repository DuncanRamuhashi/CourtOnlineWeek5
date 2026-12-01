
using System.ComponentModel.DataAnnotations;

namespace CourtOnlineWeek5.DTOs.DefetendantDTO
{
    public class DefendantDetailsDto
    {
        public string Id { get; set; } = null!;
        public string? Name { get; set; }
        public string? Idnumber { get; set; }
        public DateOnly? DateOfBirth { get; set; }
        public string? Gender { get; set; }
        public string? Address { get; set; }
        public string? Phone { get; set; }
        public string? Nationality { get; set; }
        public bool? IsInCustody { get; set; }

        public List<CourtCaseDefendantDetailsDto> CourtCaseDefendants { get; set; } = new();
    }
    public class CreateDefendantDto
    {
        [Required]
        public string Id { get; set; } = null!;

        [Required]
        [StringLength(200)]
        public string? Name { get; set; }

        public string? Idnumber { get; set; }
        public DateOnly? DateOfBirth { get; set; }
        public string? Gender { get; set; }
        public string? Address { get; set; }
        public string? Phone { get; set; }
        public string? Nationality { get; set; }
        public bool? IsInCustody { get; set; }
    }
    public class UpdateDefendantDto
    {
        [Required]
        public string Id { get; set; } = null!;

        [Required]
        [StringLength(200)]
        public string? Name { get; set; }

        public string? Idnumber { get; set; }
        public DateOnly? DateOfBirth { get; set; }
        public string? Gender { get; set; }
        public string? Address { get; set; }
        public string? Phone { get; set; }
        public string? Nationality { get; set; }
        public bool? IsInCustody { get; set; }
    }
    public class DefendantDto
    {
        public string Id { get; set; } = null!;
        public string? Name { get; set; }
        public string? Idnumber { get; set; }
        public DateOnly? DateOfBirth { get; set; }
        public string? Gender { get; set; }
        public string? Address { get; set; }
        public string? Phone { get; set; }
        public string? Nationality { get; set; }
        public bool? IsInCustody { get; set; }
    }
    public class CourtCaseDefendantDetailsDto
    {
        public string? DefendantId { get; set; }
        public int CourtCaseId { get; set; }
        public string? Role { get; set; }
        public bool? IsPrimary { get; set; }

        public CourtCaseDetailsDto? CourtCase { get; set; }
    }

    public class CourtCaseDetailsDto
    {
        public int Id { get; set; }
        public int OriginalCaseId { get; set; }
        public string? CaseNumber { get; set; }
        public string? Status { get; set; }

        public OriginalCaseDetailsDto? OriginalCase { get; set; }
    }

    public class OriginalCaseDetailsDto
    {
        public int Id { get; set; }
        public string? CaseNumber { get; set; }
    }
}
