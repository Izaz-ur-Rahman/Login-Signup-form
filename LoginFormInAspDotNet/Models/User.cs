using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LoginFormInAspDotNet.Models;

[Index("Email", Name = "UQ__Users__A9D1053495E076E8", IsUnique = true)]
public partial class User
{
    [Key]
    public int Id { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    [Required]
    public string Name { get; set; } = null!;

    [StringLength(10)]
    [Unicode(false)]
    [Required]
    public string Gender { get; set; } = null!;
    [Required]
    public int Age { get; set; }
    [Required]
    [StringLength(150)]
    [Unicode(false)]
    public string Email { get; set; } = null!;
    [Required]
    [StringLength(255)]
    [Unicode(false)]
    [DataType(DataType.Password)]
    public string Password { get; set; } = null!;
}
