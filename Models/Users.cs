using System;

namespace GameStoreFull;

public class User
{
    public int Id { get; set; }

    public string Username { get; set; } = null!;   

    public string PassHash { get; set; } = null!;

    public string Email {get; set;} = null!;

}
