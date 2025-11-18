using System;
using System.ComponentModel;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;
using RestaurantApp.Views.Users;
using RestaurantApp.Views.Admin;


namespace RestaurantApp.Views
{
    public partial class AboutPage : ContentPage
    {
        public AboutPage()
        {
            InitializeComponent();
        }
        private async void OnUserClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new UserLoginPage());
        }

        private async void OnAdminClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new AdminLogin());
        }

    }
}