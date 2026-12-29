using System;
using System.ComponentModel;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;

namespace GoG.WinRT.Common;

public static class ResponsiveText
{
    public static readonly DependencyProperty RoleProperty =
        DependencyProperty.RegisterAttached(
            "Role",
            typeof(string),
            typeof(ResponsiveText),
            new PropertyMetadata(null, OnRoleChanged));

    public static string GetRole(DependencyObject obj) => (string)obj.GetValue(RoleProperty);
    public static void SetRole(DependencyObject obj, string value) => obj.SetValue(RoleProperty, value);

    private static void OnRoleChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is TextBlock textBlock && e.NewValue is string role)
        {
            ApplyFontSize(textBlock, role);

            var weakTextBlock = new WeakReference<TextBlock>(textBlock);
            PropertyChangedEventHandler handler = null;
            handler = (s, args) =>
            {
                if (weakTextBlock.TryGetTarget(out var target))
                {
                    if (string.IsNullOrEmpty(args.PropertyName) || args.PropertyName == role)
                        ApplyFontSize(target, role);
                }
                else
                {
                    AppTypography.Instance.PropertyChanged -= handler;
                }
            };

            AppTypography.Instance.PropertyChanged += handler;
        }
    }

    private static void ApplyFontSize(TextBlock textBlock, string role)
    {
        switch (role)
        {
            case nameof(AppTypography.BodyFontSize):
                textBlock.FontSize = AppTypography.Instance.BodyFontSize;
                break;
            case nameof(AppTypography.HeaderFontSize):
                textBlock.FontSize = AppTypography.Instance.HeaderFontSize;
                break;
        }
    }
}