using System.Text.RegularExpressions;

namespace PumpBot;

/// <summary>붙여넣은 글(URL 여러 개 포함)에서 토큰 주소만 골라냄</summary>
public static class MintText
{
    // 앞뒤가 끊긴 32~44자만 (거래 서명처럼 긴 글자의 일부는 제외)
    private static readonly Regex Rx = new(@"(?<![1-9A-HJ-NP-Za-km-z])[1-9A-HJ-NP-Za-km-z]{32,44}(?![1-9A-HJ-NP-Za-km-z])");

    public static List<string> Extract(string? text)
    {
        var result = new List<string>();
        foreach (var word in (text ?? "").Split(new[] { ' ', '\t', '\r', '\n', ',', ';' }, StringSplitOptions.RemoveEmptyEntries))
        {
            // dexscreener 주소의 끝부분은 토큰이 아니라 거래쌍 주소라서 제외
            if (word.Contains("dexscreener.com", StringComparison.OrdinalIgnoreCase)) continue;
            foreach (Match m in Rx.Matches(word))
            {
                try
                {
                    if (Base58.Decode(m.Value).Length == 32 && !result.Contains(m.Value)) { result.Add(m.Value); break; }
                }
                catch (FormatException) { }
            }
        }
        return result;
    }
}
