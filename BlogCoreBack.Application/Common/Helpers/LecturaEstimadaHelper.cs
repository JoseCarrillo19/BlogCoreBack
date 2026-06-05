using System.Text.RegularExpressions;

namespace BlogCoreBack.Application.Common.Helpers;

public static class LecturaEstimadaHelper
{
    private const int PalabrasPorMinuto = 200;

    public static int CalcularMinutos(string? texto)
    {
        if (string.IsNullOrWhiteSpace(texto))
            return 1;

        var palabras = Regex.Matches(texto, @"\b\w+\b").Count;
        return Math.Max(1, (int)Math.Ceiling(palabras / (double)PalabrasPorMinuto));
    }
}
