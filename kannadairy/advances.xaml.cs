using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.ServiceModel.Channels;
using Windows.Foundation;
using Windows.Foundation.Collections;
using Windows.UI.Popups;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Controls.Primitives;
using Windows.UI.Xaml.Data;
using Windows.UI.Xaml.Input;
using Windows.UI.Xaml.Media;
using Windows.UI.Xaml.Navigation;

// The Blank Page item template is documented at https://go.microsoft.com/fwlink/?LinkId=234238

namespace kannadairy
{
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class advances : Page
    {
        public advances()
        {
            this.InitializeComponent();
        }

      
        private void NavigationViewItem_Tapped_6(object sender, TappedRoutedEventArgs e)
        {
            Frame.Navigate(typeof(dasboard));
        }

        private void NavigationViewItem_Tapped(object sender, TappedRoutedEventArgs e)
        {
            Frame.Navigate(typeof(farmers));
        }

        private void NavigationViewItem_Tapped_1(object sender, TappedRoutedEventArgs e)
        {
            Frame.Navigate(typeof(expenses));
        }

        private void NavigationViewItem_Tapped_2(object sender, TappedRoutedEventArgs e)
        {
            Frame.Navigate(typeof(transport));
        }

        private void NavigationViewItem_Tapped_3(object sender, TappedRoutedEventArgs e)
        {
            Frame.Navigate(typeof(collections));
        }

        private void NavigationViewItem_Tapped_4(object sender, TappedRoutedEventArgs e)
        {
            Frame.Navigate(typeof(advances));
        }
    }
}
