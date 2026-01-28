using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace GymManagement.Converters
{
    /// <summary>
    /// Converts boolean values to Visibility enum.
    /// </summary>
    public class BoolToVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool boolValue)
            {
                // If parameter is "Inverse", invert the logic
                if (parameter?.ToString() == "Inverse")
                    return boolValue ? Visibility.Collapsed : Visibility.Visible;
                
                return boolValue ? Visibility.Visible : Visibility.Collapsed;
            }
            return Visibility.Collapsed;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is Visibility visibility)
            {
                if (parameter?.ToString() == "Inverse")
                    return visibility != Visibility.Visible;
                
                return visibility == Visibility.Visible;
            }
            return false;
        }
    }

    /// <summary>
    /// Converts null values to Visibility.
    /// </summary>
    public class NullToVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            bool isNull = value == null;
            
            if (parameter?.ToString() == "Inverse")
                return isNull ? Visibility.Visible : Visibility.Collapsed;

            return isNull ? Visibility.Collapsed : Visibility.Visible;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// Converts remaining days to a status color.
    /// </summary>
    public class RemainingDaysToColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is int days)
            {
                if (days <= 0) return "#FF5252"; // Red - expired
                if (days <= 7) return "#FF9800"; // Orange - expiring soon
                if (days <= 30) return "#FFC107"; // Yellow - expiring this month
                return "#4CAF50"; // Green - active
            }
            return "#9E9E9E"; // Gray - unknown
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// Converts payment status to a color.
    /// </summary>
    public class PaymentStatusToColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return value?.ToString() switch
            {
                "Paid" => "#4CAF50",     // Green
                "Pending" => "#FF9800",  // Orange
                "Expired" => "#FF5252",  // Red
                _ => "#9E9E9E"           // Gray
            };
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// Converts an ID to a title string (e.g., 0 -> "Add Product", >0 -> "Edit Product").
    /// </summary>
    public class IdToTitleConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var prefix = parameter?.ToString() ?? "Item";
            if (value is int id && id > 0)
                return $"Edit {prefix}";
            
            return $"Add {prefix}";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
