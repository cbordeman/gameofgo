using Microsoft.Practices.Prism.Mvvm;
using System.Diagnostics;
using Windows.UI.Xaml;

namespace GoG.WinRT.Common;

public class AppTypography : ViewModel
{
    public static AppTypography Instance { get; } = new AppTypography();

    public static bool IsSnapped => Window.Current.Bounds.Width < 535;

    private const double NonSnappedHeaderFontSize = 56;
    private const double SnappedHeaderFontSize = 28;

    private const double NonSnappedSubheaderFontSize = 32;
    private const double SnappedSubheaderFontSize = 20;

    private const double NonSnappedBodyFontSize = 24;
    private const double SnappedBodyFontSize = 18;

    public void Adjust()
    {
        if (Instance != null)
        {
            //if (IsSnapped)
            if (Window.Current.Bounds.Width < 535)
            {
                Instance.HeaderFontSize = SnappedHeaderFontSize;
                Instance.SubheaderFontSize = SnappedSubheaderFontSize;
                Instance.BodyFontSize = SnappedBodyFontSize;
            }
            else
            {
                Instance.HeaderFontSize = NonSnappedHeaderFontSize;
                Instance.SubheaderFontSize = NonSnappedSubheaderFontSize;
                Instance.BodyFontSize = NonSnappedBodyFontSize;
            }
        }
        else
            Debugger.Break();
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

    private double subheaderFontSize = NonSnappedSubheaderFontSize;
    public double SubheaderFontSize
    {
        get => subheaderFontSize;
        set
        {
            if (subheaderFontSize != value)
            {
                subheaderFontSize = value;
                OnPropertyChanged(nameof(SubheaderFontSize));
            }
        }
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

    
}
