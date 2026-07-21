using System.Globalization;
using System.Text;

namespace PQRSUsuario.Developer.Repository
{
    internal static class TextNormalizer
    {
        public static string Normalize(string? value)
        {
            var trimmed = (value ?? string.Empty).Trim().ToLowerInvariant();
            var decomposed = trimmed.Normalize(NormalizationForm.FormD);
            var sb = new StringBuilder();
            foreach (var c in decomposed)
            {
                if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                {
                    sb.Append(c);
                }
            }
            return sb.ToString().Normalize(NormalizationForm.FormC);
        }
    }
}
