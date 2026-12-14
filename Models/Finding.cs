using System.ComponentModel.DataAnnotations;

namespace RecallFinder.Models;

// A notice an employee marked as relevant to a risk review, with their comment
public class Finding
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Enter the name of the risk review")]
    [StringLength(100, ErrorMessage = "Review name must be 100 characters or less")]
    [Display(Name = "Risk Review")]
    public string ReviewName { get; set; } = "";

    [Required(ErrorMessage = "Enter a comment")]
    [StringLength(1000, ErrorMessage = "Comment must be 1000 characters or less")]
    public string Comment { get; set; } = "";

    [Display(Name = "Saved On")]
    [DisplayFormat(DataFormatString = "{0:dd MMM yyyy HH:mm}")]
    public DateTime CreatedAt { get; set; }

    [Display(Name = "Last Edited")]
    [DisplayFormat(DataFormatString = "{0:dd MMM yyyy HH:mm}")]
    public DateTime? UpdatedAt { get; set; }

    // The notice this finding is about
    public int NoticeId { get; set; }
    public Notice? Notice { get; set; }
}
