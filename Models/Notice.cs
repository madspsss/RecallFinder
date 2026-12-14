using System.ComponentModel.DataAnnotations;

namespace RecallFinder.Models;

// One medical device safety or recall notice from the FDA dataset
public class Notice
{
    public int Id { get; set; }

    [Display(Name = "Product Code")]
    public string ProductCode { get; set; } = "";

    [Display(Name = "Product Type")]
    public string ProductCodeName { get; set; } = "";

    [Display(Name = "Regulation Number")]
    public string RegulationNumber { get; set; } = "";

    [Display(Name = "Recall Number")]
    public string RecallNumber { get; set; } = "";

    [Display(Name = "Product Description")]
    public string ProductDescription { get; set; } = "";

    [Display(Name = "Trade Name")]
    public string? TradeName { get; set; }

    // 1 = most serious, 2 = moderate, 3 = least serious
    [Display(Name = "Recall Class")]
    public int RecallClass { get; set; }

    [Display(Name = "Classified On")]
    [DisplayFormat(DataFormatString = "{0:dd MMM yyyy}")]
    public DateTime? ClassificationDate { get; set; }

    [Display(Name = "Posted On")]
    [DisplayFormat(DataFormatString = "{0:dd MMM yyyy}")]
    public DateTime? PostedDate { get; set; }

    [Display(Name = "Terminated On")]
    [DisplayFormat(DataFormatString = "{0:dd MMM yyyy}")]
    public DateTime? TerminationDate { get; set; }

    [Display(Name = "FEI Number")]
    public long? FeiNumber { get; set; }

    [Display(Name = "Firm")]
    public string FirmName { get; set; } = "";

    [Display(Name = "Recall Reason")]
    public string RecallReason { get; set; } = "";

    // Findings that employees have saved against this notice
    public List<Finding> Findings { get; set; } = new();
}
