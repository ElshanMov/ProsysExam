using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ImtahanProqrami.Models;

public class Student
{
    [Required(ErrorMessage = "Nömrə mütləqdir.")]
    [Range(1, 99999, ErrorMessage = "Nömrə 1 ilə 99999 arasında olmalıdır.")]
    [Display(Name = "Şagird nömrəsi")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int Number { get; set; }

    [Required(ErrorMessage = "Ad mütləqdir.")]
    [StringLength(30, ErrorMessage = "Ad 30 simvoldan uzun ola bilməz.")]
    [Display(Name = "Adı")]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Soyad mütləqdir.")]
    [StringLength(30, ErrorMessage = "Soyad 30 simvoldan uzun ola bilməz.")]
    [Display(Name = "Soyadı")]
    public string LastName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Sinif mütləqdir.")]
    [Range(1, 11, ErrorMessage = "Sinif 1 ilə 11 arasında olmalıdır.")]
    [Display(Name = "Sinif")]
    public int Class { get; set; }

    public ICollection<Exam> Exams { get; set; } = new List<Exam>();
}
