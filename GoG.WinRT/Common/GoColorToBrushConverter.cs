using CommunityToolkit.WinUI.Helpers;
using GoG.Common.Engine;
using System;
using System.Net;
using Windows.Foundation;
using Windows.UI;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Data;
using Windows.UI.Xaml.Media;

namespace GoG.WinRT.Common
{
    public class GoColorToBrushConverter : IValueConverter
    {
        private LinearGradientBrush blackBrush;
        private LinearGradientBrush whiteBrush;

        public GoColorToBrushConverter()
        {
            //  < LinearGradientBrush StartPoint = "0.5,0" EndPoint = "0.5,1" >
            //  < GradientStop Offset = "0.25" Color = "#FF4D4D4D" />
            //  < GradientStop Offset = "0.993" Color = "Black" />
            //</ LinearGradientBrush >
            blackBrush = new LinearGradientBrush()
            {
                StartPoint = new Point(0.5, 0),
                EndPoint = new Point(0.5, 1),
                GradientStops = [
                    new GradientStop()
                    {
                        Offset = 0.25,
                        Color = "#FF5A5A5A".ToColor()
                    },
                    new GradientStop()
                    {
                        Offset = 0.993,
                        Color = "#FF1D1D1D".ToColor()//Colors.Black
                    }
                ]
            };

            //  < LinearGradientBrush StartPoint = "0.5,0" EndPoint = "0.5,1" >
            //  < GradientStop Offset = "0.25" Color = "White" />
            //  < GradientStop Offset = "0.993" Color = "#FFCBCBCB" />
            //</ LinearGradientBrush >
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
                        Color = "#FFCBCBCB".ToColor()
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
