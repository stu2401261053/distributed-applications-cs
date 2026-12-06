using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace PcPartsStore.Models
{
    public class Category
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Името на категорията е задължително.")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Името трябва да е между 2 и 50 символа.")]
        [Display(Name = "Категория")]
        public string Name { get; set; } = string.Empty;

        [StringLength(300, ErrorMessage = "Описанието може да е най-много 300 символа.")]
        [Display(Name = "Описание")]
        public string? Description { get; set; }

        [Required]
        [StringLength(20)]
        [Display(Name = "Код на категория")]
        public string Code { get; set; } = string.Empty;

        [Display(Name = "Активна")]
        public bool IsActive { get; set; } = true;

        [Display(Name = "Дата на създаване")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

    
        public ICollection<Component> Components { get; set; } = new List<Component>();
    }
}