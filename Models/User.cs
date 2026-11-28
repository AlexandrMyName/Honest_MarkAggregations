using System.ComponentModel; 


namespace IKAMark.Utils.Aggregations.Models;


public sealed class User
{ 
    public long? RefId { get; set; }
    public UserRole Role { get; set; }
    public string Name { get; set; } = default!;
    public string Surname { get; set; } = default!;
    public string? Patronymic { get; set; }
    public string Login { get; set; } = default!;
    public string Password { get; set; } = default!;
    public Reservation Reservation { get; set; } 
}
 