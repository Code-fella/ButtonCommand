using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Threading.Tasks;
using Windows.Foundation;
using Windows.Foundation.Collections;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Controls.Primitives;
using Windows.UI.Xaml.Data;
using Windows.UI.Xaml.Input;
using Windows.UI.Xaml.Media;
using Windows.UI.Xaml.Navigation;

// The Blank Page item template is documented at https://go.microsoft.com/fwlink/?LinkId=402352&clcid=0x409

namespace ButtonCommand
{
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class MainPage : Page
    {
        public async Task showMessageOutput(string message)
        {
            ContentDialog viewdialog = new ContentDialog
            {
                Title = "Info",
                Content = message,
                CloseButtonText = "OK",
            };
            //We are waiting for the user the click the OK above
            await viewdialog.ShowAsync();
        }
        public MainPage()
        {
            this.InitializeComponent();
        }

        private void btnReset_Click(object sender, RoutedEventArgs e)
        {
            TextAge.Text = string.Empty;
            txtname.Text = string.Empty;
        }

        private async void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            string fullName = txtresult.Text;
            string age = TextAge.Text;


            txtresult.Text = "My name is "+ fullName+"I am "+age+" years old";
            //String interpolation
            txtresult.Text = $"My name is{fullName} and I am {age}";

           await showMessageOutput("My name is : " + fullName);
            
        }
    }
}
