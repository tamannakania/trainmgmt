using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace trainmgmt.Models;

[Table("train_data")]
public partial class TrainDatum
{
    [Key]
    [Column("train_num")]
    public int TrainNum { get; set; }

    [Column("train_name")]
    [StringLength(50)]
    [Unicode(false)]
    public string? TrainName { get; set; }

    [Column("train_type")]
    [StringLength(50)]
    [Unicode(false)]
    public string? TrainType { get; set; }

    [Column("seats")]
    public int? Seats { get; set; }
}
