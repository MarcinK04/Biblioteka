using System.Security.Cryptography;
using System.Text;

public static class Hasher
{
    public static string Hash(string input)
    {
        using var sha = SHA256.Create();
        return Convert.ToBase64String(sha.ComputeHash(Encoding.UTF8.GetBytes(input)));
    }
}
