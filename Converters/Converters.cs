using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;

namespace OverDriveXWpf.Converters
{
    // Los converters son clases especiales de WPF que transforman un valor antes de mostrarlo en la UI.
    // Por ejemplo, convierten un booleano en Visibility.Visible/Collapsed para mostrar u ocultar elementos.
    // Se registran en App.xaml y se usan en el XAML así: Visibility="{Binding IsLoading, Converter={StaticResource BoolToVis}}"

    // Convierte true → Visible, false → Collapsed
    // Uso: mostrar un elemento cuando una condición es verdadera
    [ValueConversion(typeof(bool), typeof(Visibility))]
    public class BoolToVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
            => value is true ? Visibility.Visible : Visibility.Collapsed;

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => value is Visibility.Visible;
    }

    // Convierte true → Collapsed, false → Visible (inverso del anterior)
    // Uso: mostrar un elemento cuando una condición es falsa (ej. "IsNotLoading")
    [ValueConversion(typeof(bool), typeof(Visibility))]
    public class InverseBoolToVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
            => value is true ? Visibility.Collapsed : Visibility.Visible;

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => value is Visibility.Collapsed;
    }

    // Convierte cualquier objeto no nulo → Visible, null → Collapsed
    // Uso: mostrar un elemento solo cuando hay datos (ej. el mensaje de error solo si no está vacío)
    [ValueConversion(typeof(object), typeof(Visibility))]
    public class NullToVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
            => value != null && value.ToString() != "" ? Visibility.Visible : Visibility.Collapsed;

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }

    // Inverso del anterior: null → Visible, no nulo → Collapsed
    // Menos usado, pero útil para mostrar placeholders cuando no hay datos
    [ValueConversion(typeof(object), typeof(Visibility))]
    public class NullToCollapsedConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
            => value == null ? Visibility.Visible : Visibility.Collapsed;

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }

    // Convierte el estado online de un amigo en un color: verde si está conectado, gris si no
    [ValueConversion(typeof(bool), typeof(SolidColorBrush))]
    public class OnlineStatusToBrushConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
            => value is true
                ? new SolidColorBrush(Color.FromRgb(0x4C, 0xAF, 0x50))  // verde — conectado
                : new SolidColorBrush(Color.FromRgb(0x75, 0x75, 0x75)); // gris — desconectado

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }

    // Convierte el resultado de una partida ("WIN"/"LOSS") en un color
    // Verde para victorias, rojo OverDriveX para derrotas
    [ValueConversion(typeof(string), typeof(SolidColorBrush))]
    public class ResultToColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
            => value?.ToString() == "WIN"
                ? new SolidColorBrush(Color.FromRgb(0x4C, 0xAF, 0x50))  // verde victoria
                : new SolidColorBrush(Color.FromRgb(0xE6, 0x39, 0x46)); // rojo derrota

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }

    // Convierte el resultado de una partida en texto legible en español
    [ValueConversion(typeof(string), typeof(string))]
    public class ResultToLabelConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
            => value?.ToString() == "WIN" ? "Victoria" : "Derrota";

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }

    // Convierte el rango del usuario en un color representativo de su nivel
    // Cada rango tiene su color característico (como en los juegos competitivos)
    [ValueConversion(typeof(string), typeof(SolidColorBrush))]
    public class RankToColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return (value?.ToString()?.ToLower()) switch
            {
                "master"   => new SolidColorBrush(Color.FromRgb(0xFF, 0x8C, 0x00)), // naranja — Master
                "diamond"  => new SolidColorBrush(Color.FromRgb(0x00, 0xBF, 0xFF)), // azul claro — Diamante
                "platinum" => new SolidColorBrush(Color.FromRgb(0x00, 0xE5, 0xCC)), // cian — Platino
                "gold"     => new SolidColorBrush(Color.FromRgb(0xFF, 0xD7, 0x00)), // amarillo — Oro
                "silver"   => new SolidColorBrush(Color.FromRgb(0xB0, 0xBE, 0xC5)), // gris claro — Plata
                _          => new SolidColorBrush(Color.FromRgb(0xCD, 0x7F, 0x32)), // marrón — Bronce (por defecto)
            };
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }
}
