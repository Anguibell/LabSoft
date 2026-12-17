namespace LabSoft.Application.Helpers;

public static class StringHelper
{
    public static string? NormalizarOpcional(string? valor)
        => string.IsNullOrWhiteSpace(valor) ? null : valor.Trim();
}