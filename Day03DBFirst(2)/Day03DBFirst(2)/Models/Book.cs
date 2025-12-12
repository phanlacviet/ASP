using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Day03DBFirst_2_.Models;

[Table("Book")]
public partial class Book
{
    [Key]
    [StringLength(10)]
    [Unicode(false)]
    public string BookId { get; set; } = null!;

    [StringLength(200)]
    public string Title { get; set; } = null!;

    [StringLength(100)]
    public string? Author { get; set; }

    public int? Release { get; set; }

    public double? Price { get; set; }

    [Column(TypeName = "ntext")]
    public string? Description { get; set; }

    [StringLength(100)]
    public string? Picture { get; set; }

    public int? PublisherId { get; set; }

    public int? CategoryId { get; set; }

    [ForeignKey("CategoryId")]
    [InverseProperty("Books")]
    public virtual Category? Category { get; set; }

    [InverseProperty("Book")]
    public virtual ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();

    [ForeignKey("PublisherId")]
    [InverseProperty("Books")]
    public virtual Publisher? Publisher { get; set; }
}
