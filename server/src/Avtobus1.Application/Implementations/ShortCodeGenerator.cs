using System.Security.Cryptography;
using Avtobus1.Application.Interfaces;

namespace Avtobus1.Application.Implementations;

public sealed class ShortCodeGenerator : IShortCodeGenerator
{
    private const string Chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";

    public string Generate(int length = 8)
    {
        var bytes = new byte[length];
        RandomNumberGenerator.Fill(bytes);
        var result = new char[length];
        for (var i = 0; i < length; i++)
            result[i] = Chars[bytes[i] % Chars.Length];
        return new string(result);
    }
}
