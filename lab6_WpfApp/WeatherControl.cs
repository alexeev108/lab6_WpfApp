using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace lab6_WpfApp
{
    class WeatherControl: DependencyObject
    {
        public static readonly DependencyProperty TempProperty;
        private string wind_direction;
        private int wind_speed;
        private enum PrecipitationAv
        {
            sunny,
            cloudy,
            rain,
            snow
        }
        public int Temp
        {
            get => (int)GetValue(TempProperty);
            set => SetValue(TempProperty, value);
        }
        public string WindDirection { get; set; }
        public int WindSpeed { get; set; }
        public WeatherControl(string wind_direction, int wind_speed)
        {
            this.WindDirection = wind_direction;
            this.WindSpeed = wind_speed;
        }
        static WeatherControl()
        {
            TempProperty = DependencyProperty.Register(
                nameof(Temp),
                typeof(int),
                typeof(WeatherControl),
                new FrameworkPropertyMetadata(
                    0,
                    FrameworkPropertyMetadataOptions.AffectsMeasure |
                    FrameworkPropertyMetadataOptions.AffectsRender,
                    null,
                    new CoerceValueCallback(CoerceTemp)),
                new ValidateValueCallback(ValidateTemp));                
        }

        private static bool ValidateTemp(object value)
        {
            int t = (int)value;
            if (t >= -50 && t <= 50)
                return true;
            else
                return false;
        }

        private static object CoerceTemp(DependencyObject d, object baseValue)
        {
            int t = (int)baseValue;
            if (t >= -50 && t <= 50)
                return t;
            else
                return 0;
        }
    }
}
