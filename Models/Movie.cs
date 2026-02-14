using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace Mission6_pulsipher.Models;

public class Movie
{
    [Key]
    public int id { get; set; }
    public string category { get; set; }
    public string title  { get; set; }
    public string year  { get; set; }
    public string director  { get; set; }
    public string rating  { get; set; }
    public bool? edited  { get; set; }
    public string? lentTo  { get; set; }
    [MaxLength(25)]
    public string? notes { get; set; }
}