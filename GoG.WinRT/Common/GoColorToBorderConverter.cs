using CommunityToolkit.WinUI.Helpers;
using GoG.Common.Engine;
using System;
using Windows.Foundation;
using Windows.UI;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Data;
using Windows.UI.Xaml.Media;

namespace GoG.WinRT.Common
{
    public class GoColorToBorderConverter : IValueConverter
    {
        private Brush blackBrush;
        private Brush whiteBrush;
        
        public GoColorToBorderConverter()
        {
            blackBrush = new LinearGradientBrush()
            {
                StartPoint = new Point(0.5, 0),
                EndPoint = new Point(0.5, 1),
                GradientStops = [
                    new GradientStop()
                    {
                        Offset = 0.25,
                        Color = "#44FFFFFF".ToColor()
                    },
                    new GradientStop()
                    {
                        Offset = 0.993,
                        Color = "#11FFFFFF".ToColor()//Colors.Black
                    }
                ]
            };

            whiteBrush = new LinearGradientBrush()
            {
                StartPoint = new Point(0.5, 0),
                EndPoint = new Point(0.5, 1),
                GradientStops = [
                    new GradientStop()
                    {
                        Offset = 0.25,
                        Color = Colors.White
                    },
                    new GradientStop()
                    {
                        Offset = 0.993,
                        Color = "#64000000".ToColor()
                    }
                ]
            };
        }

        public object Convert(object value, Type targetType, object parameter, string language)
        {
            if (value is GoColor color)
            {
                switch (color)
                {
                    case GoColor.Black:
                        return blackBrush;
                        break;
                    case GoColor.White:
                        return whiteBrush;
                        break;
                }
            }
            return DependencyProperty.UnsetValue;

        }

        public object ConvertBack(object value, Type targetType, object parameter, string language)
        {
            throw new NotImplementedException();
        }
    }
}
