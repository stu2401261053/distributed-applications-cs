using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PcPartsStore.Models
{
    public class Order
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Името на клиента е задължително.")]
        [StringLength(100)]
        [Display(Name = "Име на получател")]
        public string CustomerName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Адресът за доставка е задължителен.")]
        [StringLength(200)]
        [Display(Name = "Адрес за доставка")]
        public string ShippingAddress { get; set; } = string.Empty;

        [Required]
        [Range(1, 100, ErrorMessage = "Количеството трябва да е поне 1.")]
        [Display(Name = "Количество")]
        public int Quantity { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Обща сума (€)")]
        public decimal TotalPrice { get; set; }

        [Display(Name = "Дата на поръчка")]
        public DateTime OrderDate { get; set; } = DateTime.Now;

        [Required]
        [StringLength(30)]
        [Display(Name = "Статус")]
        public string Status { get; set; } = "Обработва се";

       
        [Required]
        [Display(Name = "Компонент")]
        public int ComponentId { get; set; }
        public Component? Component { get; set; }

        
        [StringLength(450)]
        public string? UserId { get; set; }
        public IdentityUser? User { get; set; }
    }
}