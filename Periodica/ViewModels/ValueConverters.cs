using System;
using Bluegrams.Periodica.Data;
using Windows.UI;
using Windows.UI.Xaml.Data;
using Bluegrams.Periodica.Helpers;
using Windows.UI.Xaml.Media;

namespace Bluegrams.Periodica.ViewModels
{
    public static class TablePositionConverter
    {
        public static bool IsDetached(int atomicNumber)
        {
            return (atomicNumber >= 58 && atomicNumber <= 71) ||
                   (atomicNumber >= 90 && atomicNumber <= 103);
        }

        public static void GetPosition(Element element, out int column, out int row)
        {
            int number = element.AtomicNumber;
            if (number >= 58 && number <= 71)
            {
                column = number - 57;
                row = 0;
                return;
            }
            if (number >= 90 && number <= 103)
            {
                column = number - 89;
                row = 1;
                return;
            }

            int group = (int)element.Group;
            int period = element.Period;
            // Groups 11–18 share columns I–VIII with groups 1–8.
            column = group > 10 ? group - 10 : group;
            // In the long periods, I–II A and III–VIII B occupy the first row.
            row = period < 4 ? period : 2 * period - 4 + (group > 10 ? 1 : 0);
        }
    }

    public class PropertyUnitConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, string language)
        {
            if (value == null || parameter == null) return value;
            return ElementManipulation.GetPropertyValue((Element)value, (string)parameter, true);
        }

        public object ConvertBack(object value, Type targetType, object parameter, string language)
        {
            throw new NotImplementedException();
        }
    }

    public class ColorThemeAdapter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, string language)
        {
            var col = ((SolidColorBrush)value).Color;
            var factor = AppTheme.Instance.IsDark ? 0.65 : 1;
            return new SolidColorBrush(Color.FromArgb(col.A, (byte)(col.R * factor), (byte)(col.G * factor), (byte)(col.B * factor)));
        }

        public object ConvertBack(object value, Type targetType, object parameter, string language)
        {
            throw new NotImplementedException();
        }
    }

    public class TemperatureUnitToBoolConverter : EnumToBoolConverter
    {
        public TemperatureUnitToBoolConverter() : base()
        {
            EnumType = typeof(TemperatureUnit);
        }
    }
}
