using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace Mission6_pulsipher.Models;

public class Movie
{
    [Key]
    public int MovieId { get; set; }
    public int CategoryId { get; set; }
    public string Title  { get; set; }
    public string Year  { get; set; }
    public string? Director { get; set; }
    public string Rating  { get; set; }
    [Required]
    public bool Edited  { get; set; }
    public string? LentTo  { get; set; }
    [Required]
    public bool CopiedToPlex { get; set; }
    [MaxLength(25)]
    public string? Notes { get; set; }
}