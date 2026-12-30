using System;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace RabbitOM.Player.Data.Contexts
{
    // TODO: finish the implementation
    public sealed class MainWindowDataContext : DataContext
    {
        public static readonly DependencyProperty MainMenuVisibilityProperty = DependencyProperty.Register( nameof(MainMenuVisibility), typeof(Visibility) , typeof(MainWindowDataContext) , new PropertyMetadata(Visibility.Visible) );
        public static readonly DependencyProperty BarAddressVisibilityProperty = DependencyProperty.Register( nameof(BarAddressVisibility), typeof(Visibility) , typeof(MainWindowDataContext) , new PropertyMetadata(Visibility.Visible) );
        public static readonly DependencyProperty InfoVisibilityProperty = DependencyProperty.Register( nameof(InfoVisibility), typeof(Visibility) , typeof(MainWindowDataContext) , new PropertyMetadata(Visibility.Collapsed,OnInfoVisibilityChanged) );
        public static readonly DependencyProperty StatisticsVisibilityProperty = DependencyProperty.Register( nameof(StatisticsVisibility), typeof(Visibility) , typeof(MainWindowDataContext) , new PropertyMetadata(Visibility.Hidden,OnStatisticsVisibilityChanged) );
        public static readonly DependencyProperty StreamingStatusProperty = DependencyProperty.Register( nameof(StreamingStatus), typeof(bool) , typeof(MainWindowDataContext) );
        public static readonly DependencyProperty SelectedSourceProperty = DependencyProperty.Register( nameof(SelectedSource), typeof(string) , typeof(MainWindowDataContext) );
        public static readonly DependencyProperty StretchImageProperty = DependencyProperty.Register( nameof(StretchImage), typeof(Stretch) , typeof(MainWindowDataContext) , new PropertyMetadata(Stretch.Fill,OnStretchImageChanged) );



        public RoutedCommand ToggleFullScreenCommand { get; } = new RoutedCommand();
        public RoutedCommand ToggleMainMenuCommand { get; } = new RoutedCommand();
        public RoutedCommand ToggleBarAddressCommand { get; } = new RoutedCommand();
        public RoutedCommand ToggleStartStopStreamingCommand { get; } = new RoutedCommand();
        public RoutedCommand ToggleStretchCommand { get; } = new RoutedCommand();
        public RoutedCommand CloseCommand { get; } = new RoutedCommand();
        public RoutedCommand StartStreamingCommand { get; } = new RoutedCommand();
        public RoutedCommand StopStreamingCommand { get; } = new RoutedCommand();
        public RoutedCommand ShowNetworkSettingsDialogCommand { get; } = new RoutedCommand();
        public RoutedCommand ShowUrisDialogCommand { get; } = new RoutedCommand();
        public RoutedCommand ShowAboutDialogCommand { get; } = new RoutedCommand();
        public RoutedCommand ShowStatisticsCommand { get; } = new RoutedCommand();
        public RoutedCommand ShowInfoCommand { get; } = new RoutedCommand();
        public RoutedCommand FocusCommand { get; } = new RoutedCommand();
        public RoutedCommand SaveImageCommand { get; } = new RoutedCommand();
        public RoutedCommand StretchCommand { get; } = new RoutedCommand();
        public RoutedCommand TabNextCommand { get; } = new RoutedCommand();
        public RoutedCommand ToggleStartScriptCommand { get; } = new RoutedCommand();




        public Visibility MainMenuVisibility
        {
            get => (Visibility) GetValue( MainMenuVisibilityProperty );
            set => SetValue( MainMenuVisibilityProperty , value );
        }

        public Visibility BarAddressVisibility
        {
            get => (Visibility) GetValue( BarAddressVisibilityProperty );
            set => SetValue( BarAddressVisibilityProperty , value );
        }

        public Visibility InfoVisibility
        {
            get => (Visibility) GetValue( InfoVisibilityProperty );
            set => SetValue( InfoVisibilityProperty , value );
        }

        public Visibility StatisticsVisibility
        {
            get => (Visibility) GetValue( StatisticsVisibilityProperty );
            set => SetValue( StatisticsVisibilityProperty , value );
        }

        public bool StreamingStatus
        {
            get => (bool) GetValue( StreamingStatusProperty );
            private set => SetValue( StreamingStatusProperty , value );
        }

        public string SelectedSource
        {
            get => GetValue( SelectedSourceProperty ) as string;
            set => SetValue( SelectedSourceProperty , value );
        }

        public Stretch StretchImage
        {
            get => (Stretch) GetValue( StretchImageProperty );
            set => SetValue( StretchImageProperty , value );
        }

        public ObservableCollection<string> Sources { get; } = new ObservableCollection<string>();



        private static void OnInfoVisibilityChanged( DependencyObject sender , DependencyPropertyChangedEventArgs e )
        {
        }

        private static void OnStatisticsVisibilityChanged( DependencyObject sender , DependencyPropertyChangedEventArgs e )
        {
        }

        private static void OnStretchImageChanged( DependencyObject sender , DependencyPropertyChangedEventArgs e )
        {
        }
    }
}
