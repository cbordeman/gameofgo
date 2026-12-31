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

    protected override void OnNavigatedTo(NavigationEventArgs e)
    {
        base.OnNavigatedTo(e);

        
    }

    private void Board_Loaded(object sender, RoutedEventArgs e)
    {
        Dispatcher.RunAsync(CoreDispatcherPriority.Low, () =>
        {
            Board.FixPieces();
        });
    }

    public void BoardScrollViewer_SizeChanged(object sender, Windows.UI.Xaml.SizeChangedEventArgs e)
    {
        double size = Math.Min(BoardScrollViewer.ViewportWidth, BoardScrollViewer.ViewportHeight);

        if (size > 0)
        {
            Board.Width = size;
            Board.Height = size;

            //Dispatcher.RunAsync(CoreDispatcherPriority.High, () =>
            //{
            //    //var size = Math.Min(BottomRow.ActualHeight, LeftColumn.ActualWidth);
            //    //SmallBoardScrollViewer.Width = SmallBoardScrollViewer.Height = size;
            //    //SmallBoard.Width = SmallBoard.Height = size;

            //    Board.FixPieces();
            //});
        }
    }

    private GamePageViewModel _viewModel;

    private void OnDataContextChanged(FrameworkElement sender, DataContextChangedEventArgs args)
    {
        // Unsubscribe from old viewmodel's events.
        if (_viewModel != null)
            _viewModel.PropertyChanged -= ViewModelOnPropertyChanged;


        _viewModel = DataContext as GamePageViewModel;

        // Subscribe to new viewmodel's events.
        if (_viewModel != null)
        {
            _viewModel.PropertyChanged += ViewModelOnPropertyChanged;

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
        if (_viewModel == null)
            return;

        switch (propertyName)
        {
            case nameof(GamePageViewModel.MessageText):
                if (!String.IsNullOrEmpty(_viewModel.MessageText))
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