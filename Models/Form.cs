using System.ComponentModel.DataAnnotations;

namespace trainmgmt.Models;

public partial class Form
{
    public int Pnr { get; set; }

    [Required]
    [StringLength(50)]
    public string Fullname { get; set; } = null!;

    [Required]
    [StringLength(50)]
    [EmailAddress]
    public string Email { get; set; } = null!;

    [Required]
    [StringLength(50)]
    public string Mob { get; set; } = null!;

    public DateOnly Dob { get; set; }

    [Required]
    [StringLength(50)]
    public string Gender { get; set; } = null!;

    [Required]
    [StringLength(50)]
    public string Travelclass { get; set; } = null!;

    public bool Meal { get; set; }

    [Required]
    [StringLength(50)]
    public string Address { get; set; } = null!;
}
