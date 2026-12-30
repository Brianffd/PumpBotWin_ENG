using System.Numerics;
using System.Text;

namespace PumpBot;

/// <summary>솔라나 주소/개인키에 쓰는 Base58 인코딩</summary>
public static class Base58
{
    private const string Alphabet = "123456789ABCDEFGHJKLMNPQRSTUVWXYZabcdefghijkmnopqrstuvwxyz";

    public static byte[] Decode(string s)
    {
        BigInteger n = BigInteger.Zero;
        foreach (char c in s)
        {
            int d = Alphabet.IndexOf(c);
            if (d < 0) throw new FormatException("Not a Base58 character: " + c);
            n = n * 58 + d;
        }
        byte[] body = n.IsZero ? Array.Empty<byte>() : n.ToByteArray(isUnsigned: true, isBigEndian: true);
        int zeros = 0;
        while (zeros < s.Length && s[zeros] == '1') zeros++;
        var res = new byte[zeros + body.Length];
        Array.Copy(body, 0, res, zeros, body.Length);
        return res;
    }

    public static string Encode(byte[] data)
    {
        var n = new BigInteger(data, isUnsigned: true, isBigEndian: true);
        var sb = new StringBuilder();
        while (n > 0)
        {
            n = BigInteger.DivRem(n, 58, out var rem);
            sb.Insert(0, Alphabet[(int)rem]);
        }
        foreach (byte b in data) { if (b == 0) sb.Insert(0, '1'); else break; }
        return sb.ToString();
    }
}
