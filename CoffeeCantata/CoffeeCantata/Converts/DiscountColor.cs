using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace CoffeeCantata.Converts
{
    public class DiscountColor : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var product = value as Models.Towars;

            if (product != null)
            {
                if (product.StockQuantity == 0)
                {
                    return new SolidColorBrush(Colors.LightGray);
                }

                if (product.ActiveDiscount > 15)
                {
                    return new SolidColorBrush((Color)ColorConverter.ConvertFromString("#CD853F"));
                }
            }

            return new SolidColorBrush(Colors.White);
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}