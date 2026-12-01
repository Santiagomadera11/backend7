using Microsoft.AspNetCore.Identity;

namespace Syspharma.API.Services
{
    /// <summary>Mensajes de Identity en español, porque se muestran directamente al usuario.</summary>
    public class SpanishIdentityErrorDescriber : IdentityErrorDescriber
    {
        private static IdentityError Error(string code, string description) => new() { Code = code, Description = description };

        public override IdentityError DefaultError() =>
            Error(nameof(DefaultError), "Ocurrió un error inesperado.");

        public override IdentityError PasswordTooShort(int length) =>
            Error(nameof(PasswordTooShort), $"La contraseña debe tener al menos {length} caracteres.");

        public override IdentityError PasswordRequiresUpper() =>
            Error(nameof(PasswordRequiresUpper), "La contraseña debe tener al menos una letra mayúscula.");

        public override IdentityError PasswordRequiresLower() =>
            Error(nameof(PasswordRequiresLower), "La contraseña debe tener al menos una letra minúscula.");

        public override IdentityError PasswordRequiresDigit() =>
            Error(nameof(PasswordRequiresDigit), "La contraseña debe tener al menos un número.");

        public override IdentityError PasswordRequiresNonAlphanumeric() =>
            Error(nameof(PasswordRequiresNonAlphanumeric), "La contraseña debe tener al menos un símbolo (por ejemplo * . @ #).");

        public override IdentityError PasswordMismatch() =>
            Error(nameof(PasswordMismatch), "La contraseña actual no es correcta.");

        public override IdentityError DuplicateUserName(string userName) =>
            Error(nameof(DuplicateUserName), "El correo ya está registrado.");

        public override IdentityError DuplicateEmail(string email) =>
            Error(nameof(DuplicateEmail), "El correo ya está registrado.");

        public override IdentityError InvalidUserName(string? userName) =>
            Error(nameof(InvalidUserName), "El correo no es válido: usa solo letras sin tildes ni ñ, números y los símbolos - . _ @ +");

        public override IdentityError InvalidEmail(string? email) =>
            Error(nameof(InvalidEmail), "El correo no es válido.");

        public override IdentityError InvalidToken() =>
            Error(nameof(InvalidToken), "El enlace o código no es válido o ya venció.");
    }
}
