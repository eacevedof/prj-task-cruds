using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using TaskCSharp.Modules.Users.Domain.Enums;

namespace TaskCSharp.Modules.Users.Domain.Services;

/// <summary>
/// User write validation rules (create and update).
/// Mirrors Java: modules.users.domain.services.UserFieldsValidator
/// </summary>
public sealed class UserFieldsValidator
{
    public const int USER_NAME_MIN_LENGTH = 3;
    public const int USER_NAME_MAX_LENGTH = 50;
    public const int USER_EMAIL_MAX_LENGTH = 150;
    public const int PASSWORD_MIN_LENGTH = 8;
    public const int PASSWORD_MAX_BYTES = 72;
    private const int USER_EMAIL_LOCAL_PART_MAX_LENGTH = 64;

    private static readonly Regex UserNamePattern = new("^[A-Za-z0-9._-]+$", RegexOptions.Compiled);
    private static readonly Regex UserEmailPattern = new(
        "^[A-Za-z0-9!#$%&'*+/=?^_`{|}~-]+(?:\\.[A-Za-z0-9!#$%&'*+/=?^_`{|}~-]+)*" +
        "@(?:[A-Za-z0-9](?:[A-Za-z0-9-]{0,61}[A-Za-z0-9])?\\.)+[A-Za-z0-9](?:[A-Za-z0-9-]{0,61}[A-Za-z0-9])?$",
        RegexOptions.Compiled);

    public static UserFieldsValidator GetInstance() => new();

    public List<string> GetErrors(string userName, string userEmail)
    {
        var errors = new List<string>();
        var userNameLength = CodePointCount(userName);
        if (userName.Length == 0)
        {
            errors.Add(UsersKeyEnum.USER_NAME + ": " + UsersMessageEnum.FIELD_IS_REQUIRED);
        }
        else if (userNameLength < USER_NAME_MIN_LENGTH)
        {
            errors.Add(UsersKeyEnum.USER_NAME + ": " +
                string.Format(CultureInfo.InvariantCulture, UsersMessageEnum.MIN_LENGTH_IS_X, USER_NAME_MIN_LENGTH));
        }
        else if (userNameLength > USER_NAME_MAX_LENGTH)
        {
            errors.Add(UsersKeyEnum.USER_NAME + ": " +
                string.Format(CultureInfo.InvariantCulture, UsersMessageEnum.MAX_LENGTH_IS_X, USER_NAME_MAX_LENGTH));
        }
        else if (!UserNamePattern.IsMatch(userName))
        {
            errors.Add(UsersKeyEnum.USER_NAME + ": " + UsersMessageEnum.ONLY_LETTERS_DIGITS_DOT_UNDERSCORE_HYPHEN);
        }

        if (userEmail.Length == 0)
        {
            errors.Add(UsersKeyEnum.USER_EMAIL + ": " + UsersMessageEnum.FIELD_IS_REQUIRED);
        }
        else if (CodePointCount(userEmail) > USER_EMAIL_MAX_LENGTH)
        {
            errors.Add(UsersKeyEnum.USER_EMAIL + ": " +
                string.Format(CultureInfo.InvariantCulture, UsersMessageEnum.MAX_LENGTH_IS_X, USER_EMAIL_MAX_LENGTH));
        }
        else if (!IsValidEmail(userEmail))
        {
            errors.Add(UsersKeyEnum.USER_EMAIL + ": " + UsersMessageEnum.INVALID_EMAIL);
        }
        return errors;
    }

    public List<string> GetPasswordErrors(string password)
    {
        if (password.Length == 0)
            return [UsersKeyEnum.PASSWORD + ": " + UsersMessageEnum.FIELD_IS_REQUIRED];
        if (CodePointCount(password) < PASSWORD_MIN_LENGTH)
            return
            [
                UsersKeyEnum.PASSWORD + ": " +
                string.Format(CultureInfo.InvariantCulture, UsersMessageEnum.MIN_LENGTH_IS_X, PASSWORD_MIN_LENGTH)
            ];
        if (Encoding.UTF8.GetByteCount(password) > PASSWORD_MAX_BYTES)
            return
            [
                UsersKeyEnum.PASSWORD + ": " +
                string.Format(CultureInfo.InvariantCulture, UsersMessageEnum.MAX_LENGTH_IS_X, PASSWORD_MAX_BYTES)
            ];
        return [];
    }

    private static bool IsValidEmail(string userEmail)
    {
        var localPart = userEmail.Split('@')[0];
        return localPart.Length <= USER_EMAIL_LOCAL_PART_MAX_LENGTH && UserEmailPattern.IsMatch(userEmail);
    }

    private static int CodePointCount(string text) => text.EnumerateRunes().Count();
}
