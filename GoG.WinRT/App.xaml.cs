using GoG.Common.Engine;
using GoG.WinRT.Common;
using GoG.WinRT.Services;
using Microsoft.HockeyApp;
using Microsoft.Practices.Prism.Mvvm;
using System;
using System.Threading.Tasks;
using Unity;
using Unity.Lifetime;
using Windows.ApplicationModel.Activation;
using Windows.UI.Core;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Navigation;

namespace GoG.WinRT
{
    /// <summary>
    /// Provides application-specific behavior to supplement the default Application class.
    /// </summary>
    public sealed partial class App : MvvmAppBase
    {
        public App()
        {
            _ = HockeyClient.Current.Configure("98be9ebbbbd7439cbb22b51a29fd6e51",
                new TelemetryConfiguration()
                {
                    EnableDiagnostics = true

                    //DescriptionLoader = ex =>
                    //{
                    //    var msg = new StringBuilder();

                    //    ex = ex.GetBaseException();

                    //    msg.AppendLine("Base Exception Type: " + ex.GetType().FullName);

                    //    if (_container != null)
                    //    {
                    //        var nav = this.NavigationService;
                    //        if (nav != null)
                    //            msg.AppendLine("INavigationService.CanGoBack() == " + nav.CanGoBack());

                    //    }

                    //    if (Window.Current == null)
                    //        msg.AppendLine("Window.Current is NULL.");
                    //    else
                    //    {
                    //        if (Window.Current.Content == null)
                    //            msg.AppendLine("Window.Current.Content is NULL.");
                    //        else
                    //        {
                    //            var rf = Window.Current.Content as Frame;
                    //            if (rf == null)
                    //                msg.AppendLine("Root frame is NULL.");
                    //            else
                    //            {
                    //                msg.AppendLine("rootFrame.CurrentSourcePageType is " + rf.CurrentSourcePageType.Name);
                    //                if (rf.BackStack != null)
                    //                    foreach (var p in rf.BackStack)
                    //                        msg.AppendLine("Back page: " + p.SourcePageType.Name);
                    //                if (rf.ForwardStack != null)
                    //                    foreach (var p in rf.ForwardStack)
                    //                        msg.AppendLine("Forward page: " + p.SourcePageType.Name);
                    //            }
                    //        }
                    //    }

                    //    if (ex.Source != null)
                    //        msg.AppendLine("Source: " + ex.Source);

                    //    if (ex.Data != null && ex.Data.Keys.Count > 0)
                    //        foreach (var d in ex.Data.Keys)
                    //            msg.AppendLine(d.ToString());

                    //    if (ex.InnerException != null)
                    //        msg.AppendLine(
                    //            $"INNER Exception HResult: {ex.HResult}\nINNER EXCEPTION DETAILS:\n{ex.InnerException}");

                    //    msg.AppendLine($"Message: {ex.Message}\nException HResult: {ex.HResult}");

                    //    return msg.ToString();
                    //}
                });

            this.HighContrastAdjustment = ApplicationHighContrastAdjustment.None;
            this.InitializeComponent();

            this.UnhandledException += App_UnhandledException;

            this.RequestedTheme = ApplicationTheme.Dark;
        }

        private void App_UnhandledException(object sender,
            Windows.UI.Xaml.UnhandledExceptionEventArgs e)
        {
            //e.Handled = true;

            //var msg = $"Unhandled exception:\nType: {e.GetType().Name}\nMessage: {e.Message}";
        }

        // New up the singleton container that will be used for type resolution in the app
        private readonly IUnityContainer container = new UnityContainer();

        protected override void OnRegisterKnownTypesForSerialization()
        {
            base.OnRegisterKnownTypesForSerialization();

            // These types are used in the game state.
            SessionStateService.RegisterKnownType(typeof(GoGameState));
            SessionStateService.RegisterKnownType(typeof(GoPlayer));
            SessionStateService.RegisterKnownType(typeof(PlayerType));
            SessionStateService.RegisterKnownType(typeof(GoGameStatus));
            SessionStateService.RegisterKnownType(typeof(GoColor));
            SessionStateService.RegisterKnownType(typeof(MoveType));
            SessionStateService.RegisterKnownType(typeof(GoOperation));
            SessionStateService.RegisterKnownType(typeof(MoveType));
            SessionStateService.RegisterKnownType(typeof(GoResultCode));
            SessionStateService.RegisterKnownType(typeof(GoMoveHistoryItem));
            SessionStateService.RegisterKnownType(typeof(GoMove));
            SessionStateService.RegisterKnownType(typeof(GoMoveResult));
        }

        protected override async void OnLaunched(LaunchActivatedEventArgs args)
        {
            if (args.PrelaunchActivated)
            {
                return;
            }

            base.OnLaunched(args);

            SystemNavigationManager.GetForCurrentView().BackRequested += App_BackRequested;
            Frame rootFrame = Window.Current.Content as Frame;
            rootFrame.Navigated += RootFrame_Navigated;

            Window.Current.SizeChanged += (s, e) =>
            {
                AppTypography.Instance.Adjust();
            };


            //HockeyClient.Current.Configure();TrackEvent("Event1");
        }

        private void RootFrame_Navigated(object sender, NavigationEventArgs e)
        {
            Frame rootFrame = sender as Frame;

            // Show the back button in the title bar if Frame can go back; otherwise, hide it
            SystemNavigationManager.GetForCurrentView().AppViewBackButtonVisibility =
                rootFrame.CanGoBack
                    ? AppViewBackButtonVisibility.Visible
                    : AppViewBackButtonVisibility.Collapsed;
        }

        private void App_BackRequested(object sender, BackRequestedEventArgs e)
        {
            Frame rootFrame = Window.Current.Content as Frame;

            if (rootFrame != null && rootFrame.CanGoBack && !e.Handled)
            {
                e.Handled = true;
                rootFrame.GoBack();
            }
        }

        /// <summary>
        /// Required override. Generally you do your initial navigation to launch page, or 
        /// to the page approriate based on a search, sharing, or secondary tile launch of the app
        /// </summary>
        /// <param name="args">The launch arguments passed to the application</param>
        protected override async Task OnLaunchApplicationAsync(LaunchActivatedEventArgs args)
        {
            // Use the logical name for the view to navigate to. The default convention
            // in the NavigationService will be to append "Page" to the name and look 
            // for that page in a .Views child namespace in the project. IF you want another convention
            // for mapping view names to view types, you can override 
            // the MvvmAppBase.GetPageNameToTypeResolver method
            if (args.PreviousExecutionState != ApplicationExecutionState.Terminated)
                NavigationService.Navigate("SinglePlayer", null);
        }



        /// <summary>
        /// This is the place you initialize your services and set default factory or default resolver for the view model locator
        /// </summary>
        /// <param name="args">The same launch arguments passed when the app starts.</param>
        protected override async Task OnInitializeAsync(IActivatedEventArgs args)
        {
            // Register MvvmAppBase services with the container so that view models can take dependencies on them
            container.RegisterInstance(SessionStateService);
            container.RegisterInstance(NavigationService);
            // Register any app specific types with the container
            container.RegisterType(typeof(IDataRepository), typeof(DataRepository), new ContainerControlledLifetimeManager());

            // Set a factory for the ViewModelLocator to use the container to construct view models so their 
            // dependencies get injected by the container
            ViewModelLocationProvider.SetDefaultViewModelFactory((viewModelType) => container.Resolve(viewModelType));

        }

        protected override object Resolve(Type type)
        {
            return container.Resolve(type);
        }
    }
}
