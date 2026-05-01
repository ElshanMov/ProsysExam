using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ImtahanProqrami.Models;

public class Subject
{
    [Required(ErrorMessage = "Dərsin kodu mütləqdir.")]
    [StringLength(3, MinimumLength = 3, ErrorMessage = "Dərsin kodu 3 simvol olmalıdır.")]
    [Display(Name = "Dərsin kodu")]
    [Column(TypeName = "char(3)")]
    public string Code { get; set; } = string.Empty;

    [Required(ErrorMessage = "Dərsin adı mütləqdir.")]
    [StringLength(30, ErrorMessage = "Dərsin adı 30 simvoldan uzun ola bilməz.")]
    [Display(Name = "Dərsin adı")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Sinif mütləqdir.")]
    [Range(1, 11, ErrorMessage = "Sinif 1 ilə 11 arasında olmalıdır.")]
    [Display(Name = "Sinif")]
    public int Class { get; set; }

    [Required(ErrorMessage = "Müəllimin adı mütləqdir.")]
    [StringLength(20, ErrorMessage = "Ad 20 simvoldan uzun ola bilməz.")]
    [Display(Name = "Müəllimin adı")]
    public string TeacherFirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Müəllimin soyadı mütləqdir.")]
    [StringLength(20, ErrorMessage = "Soyad 20 simvoldan uzun ola bilməz.")]
    [Display(Name = "Müəllimin soyadı")]
    public string TeacherLastName { get; set; } = string.Empty;

    public ICollection<Exam> Exams { get; set; } = new List<Exam>();
}
