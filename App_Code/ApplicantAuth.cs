using System;
using System.Security.Cryptography;

public static class ApplicantAuth
{
    const int Iterations = 150000;

    public static byte[] CreateSalt()
    {
        byte[] salt = new byte[16];
        using (RandomNumberGenerator rng = RandomNumberGenerator.Create()) rng.GetBytes(salt);
        return salt;
    }

    public static byte[] Hash(string password, byte[] salt)
    {
        using (Rfc2898DeriveBytes derive = new Rfc2898DeriveBytes(password, salt, Iterations, HashAlgorithmName.SHA256))
            return derive.GetBytes(32);
    }

    public static bool Verify(string password, byte[] salt, byte[] expected)
    {
        if (salt == null || expected == null || expected.Length != 32) return false;
        byte[] actual = Hash(password, salt);
        int diff = 0;
        for (int i = 0; i < actual.Length; i++) diff |= actual[i] ^ expected[i];
        return diff == 0;
    }
}
