using GoG.WinRT.Common;
using System;
using System.ComponentModel;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;

namespace YourAppNamespace
{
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
            if (d == null) 
                return;

            if (e.NewValue is string role)
            {
                ApplyFontSize(d, role);

                var weakElement = new WeakReference<DependencyObject>(d);
                PropertyChangedEventHandler handler = null;
                handler = (s, args) =>
                {
                    if (weakElement.TryGetTarget(out var target))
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
            else
                throw new ArgumentException($"{nameof(ResponsiveText)}.Role was empty.  Should be the name of a valid property on {nameof(AppTypography)}");
        }

        private static void ApplyFontSize(DependencyObject target, string role)
        {
            double newSize;
            switch (role)
            {
                case nameof(AppTypography.BodyFontSize):
                    newSize = AppTypography.Instance.BodyFontSize;
                    break;
                case nameof(AppTypography.HeaderFontSize):
                    newSize = AppTypography.Instance.HeaderFontSize;
                    break;
                default:
                    throw new ArgumentException($"{nameof(AppTypography)}.Role \"{ role}\" is not a valid property on {nameof(AppTypography)}");
            }

            // Set FontSize based on the underlying UWP element type
            if (target is Control control)
            {
                // Covers Button, TextBox, CheckBox, RadioButton, ComboBox, etc.
                control.FontSize = newSize;
            }
            else if (target is TextBlock textBlock)
            {
                textBlock.FontSize = newSize;
            }
            else if (target is RichTextBlock richTextBlock)
            {
                richTextBlock.FontSize = newSize;
            }
            else
                throw new ArgumentException($"Cannot apply {nameof(AppTypography)}.Role attached propery to a control of type {target.GetType().Name}");
        }
    }
}
