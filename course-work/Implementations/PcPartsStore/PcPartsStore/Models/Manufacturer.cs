using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace PcPartsStore.Models
{
    public class Manufacturer
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Името на производителя е задължително.")]
        [StringLength(60, MinimumLength = 2, ErrorMessage = "Името трябва да е между 2 и 60 символа.")]
        [Display(Name = "Производител")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Държавата е задължителна.")]
        [StringLength(50)]
        [Display(Name = "Държава")]
        public string Country { get; set; } = string.Empty;

        [StringLength(150)]
        [Url(ErrorMessage = "Въведете валиден уеб адрес.")]
        [Display(Name = "Уебсайт")]
        public string? Website { get; set; }

        [Range(1900, 2026, ErrorMessage = "Въведете валидна година.")]
        [Display(Name = "Година на основаване")]
        public int FoundedYear { get; set; }

        [Display(Name = "Официален партньор")]
        public bool IsOfficialPartner { get; set; } = true;

        
        public ICollection<Component> Components { get; set; } = new List<Component>();
    }
}