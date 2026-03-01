using TrackerApp1.Models;
using TrackerApp1.PageModels;
using Microsoft.Maui.Controls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SQLite;
using System.Threading.Tasks;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Devices.Sensors;

namespace TrackerApp1.Pages
{
    public partial class MainPage : ContentPage
    {
        public MainPage(MainPageModel model)
        {
            InitializeComponent();
            BindingContext = model;
        }

        private async void OnStartTrackingClicked(object sender, EventArgs e)
        {
            await LocationService.CheckLocationPermission();
            await DatabaseConnection.InitializeDatabaseAsync();

        }
    }
}