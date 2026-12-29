using Microsoft.Practices.Prism.Mvvm;
using System.Diagnostics;
using Windows.UI.Xaml;

namespace GoG.WinRT.Common;

public class AppTypography : ViewModel
{
    public static AppTypography Instance { get; } = new AppTypography();

    public static bool IsSnapped => Window.Current.Bounds.Width < 535;

    private const double NonSnappedBodyFontSize = 32;
    private const double SnappedBodyFontSize = 20;

    private const double NonSnappedHeaderFontSize = 46;
    private const double SnappedHeaderFontSize = 28;

    public void Adjust()
    {
        if (Instance != null)
        {
            //if (IsSnapped)
            if (Window.Current.Bounds.Width < 535)
            {
                Instance.BodyFontSize = SnappedBodyFontSize;
                Instance.HeaderFontSize = SnappedHeaderFontSize;
            }
            else
            {
                Instance.BodyFontSize = NonSnappedBodyFontSize;
                Instance.HeaderFontSize = NonSnappedHeaderFontSize;
            }
        }
        else
            Debugger.Break();
    }

    private double bodyFontSize = SnappedBodyFontSize;
    public double BodyFontSize
    {
        get => bodyFontSize;
        set
        {
            if (bodyFontSize != value)
            {
                bodyFontSize = value;
                OnPropertyChanged(nameof(BodyFontSize));
            }
        }
    }

    private double headerFontSize = NonSnappedHeaderFontSize;
    public double HeaderFontSize
    {
        get => headerFontSize;
        set
        {
            if (headerFontSize != value)
            {
                headerFontSize = value;
                OnPropertyChanged(nameof(HeaderFontSize));
            }
        }
    }
}
