using System.ComponentModel.DataAnnotations;

namespace TrabalhoDoRosen.Models
{
    public class Product
    {
        public int Id { get; set; }

        [StringLength(100, MinimumLength = 3, ErrorMessage = "O nome deve ter entre 3 e 100 caracteres")]
        public string Name { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "O preço não pode ser negativo")]
        public decimal Price { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "O estoque não pode ser negativo")]
        public int Stock { get; set; }

        [Required(ErrorMessage = "A categoria é obrigatória")]
        public string Category { get; set; }
    }
}
