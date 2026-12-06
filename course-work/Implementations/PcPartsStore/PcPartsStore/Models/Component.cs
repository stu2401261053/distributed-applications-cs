using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PcPartsStore.Models
{
    public class Component
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Моделът е задължителен.")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Моделът трябва да е между 2 и 100 символа.")]
        [Display(Name = "Модел")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Серийният код е задължителен.")]
        [StringLength(30)]
        [Display(Name = "Артикулен номер (SKU)")]
        public string Sku { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "Спецификациите не може да надвишават 500 символа.")]
        [Display(Name = "Спецификации")]
        public string? Specifications { get; set; }

        [Required]
        [Range(0.01, 50000.00, ErrorMessage = "Цената трябва да е положително число.")]
        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Цена (€)")]
        public decimal Price { get; set; }

        [Required]
        [Range(0, 10000, ErrorMessage = "Наличността не може да е отрицателна.")]
        [Display(Name = "Наличност (бр.)")]
        public int StockQuantity { get; set; }

        [StringLength(250)]
        [Display(Name = "Снимка")]
        public string? ImageUrl { get; set; }

        [Display(Name = "Дата на добавяне")]
        public DateTime AddedOn { get; set; } = DateTime.Now;

      
        [Required(ErrorMessage = "Изберете категория.")]
        [Display(Name = "Категория")]
        public int CategoryId { get; set; }
        public Category? Category { get; set; }

        [Required(ErrorMessage = "Изберете производител.")]
        [Display(Name = "Производител")]
        public int ManufacturerId { get; set; }
        public Manufacturer? Manufacturer { get; set; }

        public ICollection<Order> Orders { get; set; } = new List<Order>();
    }
} 