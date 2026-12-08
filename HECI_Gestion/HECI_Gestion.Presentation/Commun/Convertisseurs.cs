using System.Globalization;
using System.Windows.Data;

namespace HECI_Gestion.Presentation.Commun;

/// <summary>Affiche une valeur stockée en centièmes (150) sous forme décimale (1,5).</summary>
public sealed class CentiemesVersDecimalConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return value switch
        {
            int centiemes => (centiemes / 100m).ToString("0.##", culture),
            _ => string.Empty
        };
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => Binding.DoNothing;
}

public sealed class BooleenVersOuiNonConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        => value is true ? "Oui" : "Non";

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => Binding.DoNothing;
}
