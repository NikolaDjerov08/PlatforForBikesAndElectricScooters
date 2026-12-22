using Microsoft.AspNetCore.Identity;

namespace PlatformForBikesAndElectricScooters.Services;

// Bulgarian texts for the Identity errors that the register and profile pages can show.
public class BulgarianIdentityErrorDescriber : IdentityErrorDescriber
{
    public override IdentityError DefaultError() =>
        Error(nameof(DefaultError), "Възникна грешка. Опитайте отново.");

    public override IdentityError DuplicateUserName(string userName) =>
        Error(nameof(DuplicateUserName), $"Вече има профил с имейл {userName}.");

    public override IdentityError InvalidUserName(string? userName) =>
        Error(nameof(InvalidUserName), "Имейлът може да съдържа само латински букви, цифри и символите - . _ @ +");

    public override IdentityError PasswordMismatch() =>
        Error(nameof(PasswordMismatch), "Текущата парола е грешна.");

    public override IdentityError PasswordTooShort(int length) =>
        Error(nameof(PasswordTooShort), $"Паролата трябва да е поне {length} символа.");

    public override IdentityError PasswordRequiresDigit() =>
        Error(nameof(PasswordRequiresDigit), "Паролата трябва да съдържа поне една цифра.");

    public override IdentityError PasswordRequiresLower() =>
        Error(nameof(PasswordRequiresLower), "Паролата трябва да съдържа поне една малка латинска буква.");

    public override IdentityError PasswordRequiresUpper() =>
        Error(nameof(PasswordRequiresUpper), "Паролата трябва да съдържа поне една главна латинска буква.");

    private static IdentityError Error(string code, string description) =>
        new() { Code = code, Description = description };
}
