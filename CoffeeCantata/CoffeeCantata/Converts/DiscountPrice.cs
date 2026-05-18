using System;
using System.Globalization;
using System.Windows.Data;

namespace CoffeeCantata.Converts
{
    public class DiscountPrice : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            if (values[0] != null && values[1] != null)
            {
                decimal price = System.Convert.ToDecimal(values[0]);
                int discount = System.Convert.ToInt32(values[1]);
                decimal discountedPrice = price - (price * discount / 100);
                return discountedPrice.ToString("F2", CultureInfo.InvariantCulture);
            }
            return "0";
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}