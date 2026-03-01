using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SQLite;
using System.Threading.Tasks;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Devices.Sensors;
//using Microsoft.Maui.Essentials;
namespace TrackerApp1.Services
{
    public static class LocationService
    {
        public static async Task CheckLocationPermission()
        {
            try
            {
                var status = await Permissions.CheckStatusAsync<Permissions.LocationWhenInUse>();
                if (status != PermissionStatus.Granted)
                {
                    status = await Permissions.RequestAsync<Permissions.LocationWhenInUse>();
                }

                if (status == PermissionStatus.Granted)
                {
                    await StartLocationTracking();
                }
                else
                {
                    // Handle permission denial
                }
            }
            catch (Exception ex)
            {
                // Handle exception
            }
        }

        private static async Task StartLocationTracking()
        {
            try
            {
                var location = await Geolocation.GetLocationAsync();
                if (location != null)
                {
                    MainPageViewModel.CurrentLocation = $"Latitude: {location.Latitude}, Longitude: {location.Longitude}";
                }
            }
            catch (Exception ex)
            {
                // Handle exception
            }
        }
    }

    public static class MainPageViewModel
    {
        public static string CurrentLocation { get; set; }
    }
}
