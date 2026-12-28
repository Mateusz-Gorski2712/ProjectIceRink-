using System.ComponentModel.DataAnnotations;

namespace IceRinkMvc.ViewModels;

public class SkateItemFormViewModel
{
    public int Id { get; set;}

    [Required(ErrorMessage = "Kod jest wymagany.")]
    [StringLength(30)]
    [Display(Name = "Kod")]
    public string Code { get; set; } = string.Empty;

    [Required(ErrorMessage = "Kategoria jest wymagana.")]
    [StringLength(50)]
    [Display(Name = "Kategoria")]
    public string Category { get; set; } = string.Empty;

    [Required(ErrorMessage = "Rozmiar jest wymagany.")]
    [StringLength(20)]
    [Display(Name = "Rozmiar")]
    public string Size { get; set; } = string.Empty;

    
    [Range(0, 1000, ErrorMessage = "Stawka musi być w zakresie 0 - 1000.")]
    [Display(Name = "Stawka / h")]
    public decimal HourlyRate { get; set; }

    [Range(0, 1000, ErrorMessage = "Łączna ilość musi być >= 0.")]
    [Display(Name = "Łącznie")]
    public int TotalQty { get; set; }

    [Range(0, 1000, ErrorMessage = "Dostępna ilość musi być >= 0.")]
    [Display(Name = "Dostępne")]
    public int AvailableQty { get; set; }

    
}