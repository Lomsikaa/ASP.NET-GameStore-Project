using System;
using GameStoreFull.Dtos;

namespace GameStoreFull.Mapping;

public static class UserMapping
{

    public static User ToUser(this RegisterDto dto)
    {
        return new User
        {
            Username = dto.Username,
            PassHash = dto.Password,
            Email = dto.Email
        };
    }

}
