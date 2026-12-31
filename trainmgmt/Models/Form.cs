using System;
using System.Collections.Generic;

namespace trainmgmt.Models;

public partial class Form
{
    public int Pnr { get; set; }

    public string Fullname { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string Mob { get; set; } = null!;

    public DateOnly Dob { get; set; }

    public string Gender { get; set; } = null!;

    public string Travelclass { get; set; } = null!;

    public bool Meal { get; set; }

    public string Address { get; set; } = null!;
}
