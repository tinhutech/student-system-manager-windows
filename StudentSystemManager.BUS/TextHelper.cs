using System.Globalization;
using System.Text;

namespace StudentSystemManager.BUS;

/// <summary>Hỗ trợ tìm kiếm tiếng Việt không phân biệt hoa thường và dấu.</summary>
public static class TextHelper
{
    /// <summary>
    /// Bỏ dấu tiếng Việt và đưa về chữ thường.
    /// Ví dụ: "Nguyễn Văn An" -> "nguyen van an", "Đặng" -> "dang".
    /// </summary>
    public static string BoDau(string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return string.Empty;

        var normalized = text.Trim().Normalize(NormalizationForm.FormD);
        var builder = new StringBuilder(normalized.Length);

        foreach (var ch in normalized)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(ch) == UnicodeCategory.NonSpacingMark)
                continue;
            builder.Append(ch);
        }

        return builder.ToString()
                      .Normalize(NormalizationForm.FormC)
                      .Replace('đ', 'd')
                      .Replace('Đ', 'D')
                      .ToLowerInvariant();
    }

    /// <summary>Đúng nếu <paramref name="nguon"/> chứa <paramref name="tuKhoa"/> (bỏ dấu, không phân biệt hoa thường).</summary>
    public static bool Chua(string? nguon, string? tuKhoa)
    {
        if (string.IsNullOrWhiteSpace(tuKhoa))
            return true;
        return BoDau(nguon).Contains(BoDau(tuKhoa));
    }
}
