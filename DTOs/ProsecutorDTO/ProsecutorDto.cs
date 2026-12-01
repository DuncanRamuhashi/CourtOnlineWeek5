
namespace CourtOnlineWeek5.DTOs.ProsecutorDTO
{
    public class ProsecutorDto
    {
        public string Id { get; set; } = null!;
        public string? Name { get; set; }
        public string? Rank { get; set; }
        public string? Office { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public bool? IsActive { get; set; }
    }

    public class CreateProsecutorDto
    {
        [System.ComponentModel.DataAnnotations.Required]
        public string Id { get; set; } = null!;

        [System.ComponentModel.DataAnnotations.Required]
        [System.ComponentModel.DataAnnotations.StringLength(200)]
        public string? Name { get; set; }

        public string? Rank { get; set; }
        public string? Office { get; set; }

        [System.ComponentModel.DataAnnotations.EmailAddress]
        public string? Email { get; set; }

        public string? Phone { get; set; }
        public bool? IsActive { get; set; } = true;
    }

    public class UpdateProsecutorDto
    {
        [System.ComponentModel.DataAnnotations.Required]
        public string Id { get; set; } = null!;

        [System.ComponentModel.DataAnnotations.Required]
        [System.ComponentModel.DataAnnotations.StringLength(200)]
        public string? Name { get; set; }

        public string? Rank { get; set; }
        public string? Office { get; set; }

        [System.ComponentModel.DataAnnotations.EmailAddress]
        public string? Email { get; set; }

        public string? Phone { get; set; }
        public bool? IsActive { get; set; }
    }
}
