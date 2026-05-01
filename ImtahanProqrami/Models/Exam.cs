using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ImtahanProqrami.Models;

public class Exam
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Dərsi seçin.")]
    [StringLength(3, MinimumLength = 3)]
    [Display(Name = "Dərs")]
    [Column(TypeName = "char(3)")]
    public string SubjectCode { get; set; } = string.Empty;

    public Subject? Subject { get; set; }

    [Required(ErrorMessage = "Şagirdi seçin.")]
    [Display(Name = "Şagird")]
    public int StudentNumber { get; set; }

    public Student? Student { get; set; }

    [Required(ErrorMessage = "İmtahan tarixi mütləqdir.")]
    [DataType(DataType.Date)]
    [Display(Name = "İmtahan tarixi")]
    public DateTime ExamDate { get; set; } = DateTime.Today;

    [Required(ErrorMessage = "Qiymət mütləqdir.")]
    [Range(1, 5, ErrorMessage = "Qiymət 1 ilə 5 arasında olmalıdır.")]
    [Display(Name = "Qiymət")]
    public int Mark { get; set; }
}
