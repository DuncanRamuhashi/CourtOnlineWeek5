using System.ComponentModel.DataAnnotations;

namespace CourtOnlineWeek5.DTOs.ChargeDTO
{
    // Used to display charge information, including associated records
    public class ChargeDto
    {
        public int Id { get; set; }

        public string Name { get; set; } = null!;

        public int CourtCaseId { get; set; }

        public string? ChargeCode { get; set; }

        public string? Statute { get; set; }

        public string? Description { get; set; }

        public string? Plea { get; set; }

        public string? Severity { get; set; }

        // Associated court case information
        public CourtCaseDto? CourtCase { get; set; }
    }

    // Used to display associated court case information
    public class CourtCaseDto
    {
        public int Id { get; set; }

        public int OriginalCaseId { get; set; }

        public string? CaseNumber { get; set; }

        // Associated original case
        public OriginalCaseDto? OriginalCase { get; set; }
    }

    // Used to display original case information
    public class OriginalCaseDto
    {
        public int Id { get; set; }

        public string? Name { get; set; }
    }

    // Used when creating a new charge
    public class CreateChargeDto
    {
        [Required(ErrorMessage = "Charge name is required.")]
        [StringLength(200, ErrorMessage = "Charge name cannot exceed 200 characters.")]
        public string Name { get; set; } = null!;

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Select a valid court case.")]
        public int CourtCaseId { get; set; }

        [StringLength(50)]
        public string? ChargeCode { get; set; }

        [StringLength(200)]
        public string? Statute { get; set; }

        [StringLength(500)]
        public string? Description { get; set; }

        [StringLength(50)]
        public string? Plea { get; set; }

        [StringLength(30)]
        public string? Severity { get; set; }
    }

    // Used when updating an existing charge
    public class UpdateChargeDto
    {
        [Required(ErrorMessage = "Charge name is required.")]
        [StringLength(200, ErrorMessage = "Charge name cannot exceed 200 characters.")]
        public string Name { get; set; } = null!;

        [StringLength(50)]
        public string? ChargeCode { get; set; }

        [StringLength(200)]
        public string? Statute { get; set; }

        [StringLength(500)]
        public string? Description { get; set; }

        [StringLength(50)]
        public string? Plea { get; set; }

        [StringLength(30)]
        public string? Severity { get; set; }
    }
}
