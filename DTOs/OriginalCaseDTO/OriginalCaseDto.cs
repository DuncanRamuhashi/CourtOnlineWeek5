using System.ComponentModel.DataAnnotations;

namespace CourtOnlineWeek5.DTOs.OriginalCaseDTO
{
    // Used to display original case information
    public class OriginalCaseDto
    {
        public int Id { get; set; }

        public string? CaseNumber { get; set; }

        public string? Name { get; set; }

        public DateTime? Date { get; set; }

        public string? Description { get; set; }

        public string? CaseType { get; set; }

        public string? Priority { get; set; }

        public string? ReportedBy { get; set; }

        // Relationship: One OriginalCase has many CourtCases
        public int CourtCaseCount { get; set; }

        public List<int> CourtCaseIds { get; set; } = new();
    }

    // Used to register an original case
    public class CreateOriginalCaseDto
    {
        [Required]
        [StringLength(100)]
        public string? CaseNumber { get; set; }

        [Required]
        [StringLength(200)]
        public string? Name { get; set; }

        public DateTime? Date { get; set; }

        public string? Description { get; set; }

        public string? CaseType { get; set; }

        public string? Priority { get; set; }

        public string? ReportedBy { get; set; }
    }

    // Used to update an original case
    public class UpdateOriginalCaseDto
    {
        [Required]
        [StringLength(100)]
        public string? CaseNumber { get; set; }

        [Required]
        [StringLength(200)]
        public string? Name { get; set; }

        public DateTime? Date { get; set; }

        public string? Description { get; set; }

        public string? CaseType { get; set; }

        public string? Priority { get; set; }

        public string? ReportedBy { get; set; }
    }
}