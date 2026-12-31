using Windows.Foundation;
using Windows.UI.ViewManagement;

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

        //this.SizeChanged += OnSizeChanged;
        //this.DataContextChanged += OnDataContextChanged;
    }

    //private GamePageViewModel _viewModel;

    //private void OnDataContextChanged(FrameworkElement sender, DataContextChangedEventArgs args)
    //{
    //    // Unsubscribe from old viewmodel's events.
    //    //if (_viewModel != null)
    //    //    _viewModel.PropertyChanged -= ViewModelOnPropertyChanged;


    //    //_viewModel = DataContext as GamePageViewModel;

    //    // Subscribe to new viewmodel's events.
    //    //if (_viewModel != null)
    //    //{
    //    //    _viewModel.PropertyChanged += ViewModelOnPropertyChanged;

    //    //    AdjustToVm(nameof(GamePageViewModel.WhoseTurn));
    //    //    AdjustToVm(nameof(GamePageViewModel.MessageText));
    //    //}
    //}

    //private void ViewModelOnPropertyChanged(object sender, PropertyChangedEventArgs propertyChangedEventArgs)
    //{
    //    AdjustToVm(propertyChangedEventArgs.PropertyName);
    //}

    //private void AdjustToVm(string propertyName)
    //{
    //    if (_viewModel == null)
    //        return;

    //    switch (propertyName)
    //    {
    //        case nameof(GamePageViewModel.MessageText):
    //            if (!String.IsNullOrEmpty(_viewModel.MessageText))
    //            {
    //                Board.DisplayMessageAnimation();
    //            }
    //            else
    //            {
    //                Board.HideMessageAnimation();
    //            }
    //            break;
    //        case nameof(GamePageViewModel.WhoseTurn):
    //            if (_viewModel.WhoseTurn == 0)
    //            {
    //                BouncePlayer1Storyboard.Begin();
    //                BouncePlayer2Storyboard.Stop();
    //            }
    //            else
    //            {
    //                BouncePlayer1Storyboard.Stop();
    //                BouncePlayer2Storyboard.Begin();
    //            }
    //            break;
    //    }
    //}

    //private void OnSizeChanged(object sender, SizeChangedEventArgs sizeChangedEventArgs)
    //{
    //    if (sizeChangedEventArgs.NewSize.Width < sizeChangedEventArgs.NewSize.Height)
    //    {

    //    }
    //    else
    //    {

    //    }
    //}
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