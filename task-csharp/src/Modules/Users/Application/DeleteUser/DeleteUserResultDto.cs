using System.Collections.Generic;
using TaskCSharp.Modules.Shared.Application;
using TaskCSharp.Modules.Users.Domain.Enums;

namespace TaskCSharp.Modules.Users.Application.DeleteUser;

public sealed class DeleteUserResultDto
{
    public string UserUuid { get; private set; } = "";
    public int Affected { get; private set; }

    private DeleteUserResultDto() { }

    public static DeleteUserResultDto FromPrimitives(IDictionary<string, object?> primitives)
    {
        var resultDto = new DeleteUserResultDto();
        resultDto.UserUuid = Primitives.GetTrimmedString(
            primitives.TryGetValue(UsersKeyEnum.USER_UUID, out var uuidValue) ? uuidValue : null);
        resultDto.Affected = Primitives.GetInt(
            primitives.TryGetValue(UsersKeyEnum.AFFECTED, out var affectedValue) ? affectedValue : null);
        return resultDto;
    }

    public IDictionary<string, object?> ToPrimitives() => new Dictionary<string, object?>
    {
        [UsersKeyEnum.USER_UUID] = UserUuid,
        [UsersKeyEnum.AFFECTED] = Affected
    };
}
