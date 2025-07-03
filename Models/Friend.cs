using System.ComponentModel.DataAnnotations;

public class Friend
{
    public int id { get; set; }
    [Required]
    public string firstName { get; set; }
    [Required]
    public string lastName { get; set; }
    public string phoneNumber { get; set; }
    public bool isFavorite { get; set; }
    public string gender { get; set; }
    public DateOnly birthDay { get; set; }
    public string remark { get; set; }
}