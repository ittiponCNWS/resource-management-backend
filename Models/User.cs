using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using JsonIgnoreAttribute = Newtonsoft.Json.JsonIgnoreAttribute;

[Index(nameof(userName), IsUnique = true)]
[Index(nameof(statusID), IsUnique = false)]
public class User
{
    public int userID { get; set; }
    [Required]
    public string userName { get; set; }
    [Required]
    [JsonPropertyName("password")]
    public string passwordHash { get; set; } // เก็บเป็น string    
    [Required]
    public string firstName { get; set; }
    [Required]
    public string lastName { get; set; }
    public DateOnly dateOfBirth { get; set; }
    public string gender { get; set; }
    public string phoneNumber { get; set; }
    public DateTime registerDate { get; set; }
    public int roleID { get; set; }
    [JsonIgnore] // ✅ prevent binding or validation on input
    public Role userRole { get; set; }
    public int statusID { get; set; }
    [JsonIgnore] // ✅ prevent binding or validation on input
    public Status status { get; set; }

}

public class Status
{
    public int statusID { get; set; }
    public string statusName { get; set; }
    public User user { get; set; } // บอกว่ามี 1 User ใช้สถานะนี้อยู่

}

