using Windows.UI.Xaml;
using Windows.UI.Xaml.Media.Animation;

namespace GoG.WinRT.Common;

public static class StoryboardHelper
{
    // Note: AStoryboard has the 'A' in front so that it is sorted
    // by XAML Styler to before the IsPlaying property in the XAML.
    // This is necessary for the code to work correctly.
    public static readonly DependencyProperty AStoryboardProperty =
        DependencyProperty.RegisterAttached(
            "AStoryboard",
            typeof(Storyboard),
            typeof(StoryboardHelper),
            new PropertyMetadata(null));

    public static Storyboard GetAStoryboard(DependencyObject obj) => (Storyboard)obj.GetValue(AStoryboardProperty);
    public static void SetAStoryboard(DependencyObject obj, Storyboard value) => obj.SetValue(AStoryboardProperty, value);

    public static readonly DependencyProperty IsPlayingProperty =
        DependencyProperty.RegisterAttached(
            "IsPlaying",
            typeof(bool),
            typeof(StoryboardHelper),
            new PropertyMetadata(false, OnIsPlayingChanged));

    public static bool GetIsPlaying(DependencyObject obj) => (bool)obj.GetValue(IsPlayingProperty);
    public static void SetIsPlaying(DependencyObject obj, bool value) => obj.SetValue(IsPlayingProperty, value);

    private static void OnIsPlayingChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var storyboard = GetAStoryboard(d);
        if (storyboard == null) return;

        if ((bool)e.NewValue)
            storyboard.Begin();
        else
            storyboard.Stop();
    }
}
