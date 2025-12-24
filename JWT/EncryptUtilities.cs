using System.Security.Cryptography;
using System.Text;

public class EncryptUtilities
{
    // Hashea una contraseña con SHA256
    public string EncriptarSHA256(string input)
    {
        using (SHA256 sha256Hash = SHA256.Create())
        {
            byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(input));

            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < bytes.Length; i++)
            {
                sb.Append(bytes[i].ToString("x2"));
            }

            return sb.ToString();
        }
    }

    // Hashea una contraseña con BCrypt (recomendado para nuevos usuarios)
    public string HashPassword(string password)
    {
        return BCrypt.Net.BCrypt.HashPassword(password);
    }

    // Verifica la contraseña detectando el tipo de hash (BCrypt o SHA256)
    public bool VerifyPassword(string plainPassword, string hashedPassword)
    {
        // Detecta si es un hash de BCrypt (comienza con $2)
        if (hashedPassword.StartsWith("$2"))
        {
            return BCrypt.Net.BCrypt.Verify(plainPassword, hashedPassword);
        }
        else
        {
            // Asume que es un hash SHA256 y compara
            var sha256Hash = EncriptarSHA256(plainPassword);
            return hashedPassword == sha256Hash;
        }
    }
}
