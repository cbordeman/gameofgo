using GoG.WinRT.ViewModels;
using System;
using System.ComponentModel;
using Windows.Foundation;
using Windows.UI.Core;
using Windows.UI.ViewManagement;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Navigation;

namespace GoG.WinRT.Views;

/// <summary>
/// A basic page that provides characteristics common to most applications.
/// </summary>
public sealed partial class GamePage
{
    public GamePage()
    {
        this.InitializeComponent();

        // Set the min size to 250 * 400
        ApplicationView.GetForCurrentView().SetPreferredMinSize(new Size { Width = 330, Height = 400 });

        this.SizeChanged += OnSizeChanged;
        this.DataContextChanged += OnDataContextChanged;

        Board.Loaded += Board_Loaded;
    }

    private void Board_Loaded(object sender, RoutedEventArgs e)
    {
        _ = Dispatcher.RunAsync(CoreDispatcherPriority.Low, Board.FixPieces);
    }

    public void BoardScrollViewer_SizeChanged(object sender, Windows.UI.Xaml.SizeChangedEventArgs e)
    {
        var size = Math.Min(BoardScrollViewer.ViewportWidth, BoardScrollViewer.ViewportHeight);

        if (size > 0)
        {
            Board.Width = size;
            Board.Height = size;            
        }
    }

    private GamePageViewModel viewModel;

    private void OnDataContextChanged(FrameworkElement sender, DataContextChangedEventArgs args)
    {
        // Unsubscribe from old viewmodel's events.
        if (viewModel != null)
            viewModel.PropertyChanged -= ViewModelOnPropertyChanged;


        viewModel = DataContext as GamePageViewModel;

        // Subscribe to new viewmodel's events.
        if (viewModel != null)
        {
            viewModel.PropertyChanged += ViewModelOnPropertyChanged;

            AdjustToVm(nameof(GamePageViewModel.WhoseTurn));
            AdjustToVm(nameof(GamePageViewModel.MessageText));
        }
    }

    private void ViewModelOnPropertyChanged(object sender, PropertyChangedEventArgs propertyChangedEventArgs)
    {
        if (sender is null)
        {
            throw new ArgumentNullException(nameof(sender));
        }

        if (propertyChangedEventArgs is null)
        {
            throw new ArgumentNullException(nameof(propertyChangedEventArgs));
        }

        AdjustToVm(propertyChangedEventArgs.PropertyName);
    }

    private void AdjustToVm(string propertyName)
    {
        if (viewModel == null)
            return;

        switch (propertyName)
        {
            case nameof(GamePageViewModel.MessageText):
                if (!String.IsNullOrEmpty(viewModel.MessageText))
                {
                    Board.DisplayMessageAnimation();
                }
                else
                {
                    Board.HideMessageAnimation();
                }
                break;
            default:
                break;
        }
    }

    private void OnSizeChanged(object sender, SizeChangedEventArgs sizeChangedEventArgs)
    {
        if (sizeChangedEventArgs.NewSize.Width < sizeChangedEventArgs.NewSize.Height)
        {

        }
        else
        {

        }
    }
}

//public class GoColorTemplateSelector : DataTemplateSelector
//{
//    public DataTemplate BlackTemplate { get; set; }
//    public DataTemplate WhiteTemplate { get; set; }

//    protected override DataTemplate SelectTemplateCore(object item, DependencyObject container)
//    {
//        if (item is GoColor state)
//        {
//            return state switch
//            {
//                GoColor.Black => BlackTemplate,
//                GoColor.White => WhiteTemplate,
//                _ => base.SelectTemplateCore(item, container)
//            };
//        }
//        return base.SelectTemplateCore(item, container);
//    }
//}