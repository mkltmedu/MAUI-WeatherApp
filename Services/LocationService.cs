using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectOne.Services
{
    public class LocationService
    {
        /// <summary>
        /// Gets the current device location.
        /// </summary>
        /// <returns>Location object or null if unable to get location</returns>
        public async Task<Location> GetCurrentLocationAsync()
        {
            try
            {
                var request = new GeolocationRequest(GeolocationAccuracy.Medium, TimeSpan.FromSeconds(10));
                var location = await Geolocation.Default.GetLocationAsync(request);
                return location;
            }
            catch (FeatureNotEnabledException ex)
            {
                Debug.WriteLine($"Geolocation not enabled: {ex.Message}");
                throw new LocationServiceException("Please enable location services.", ex);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Unable to get location: {ex.Message}");
                throw new LocationServiceException("Unable to get location.", ex);
            }
        }

        /// <summary>
        /// Gets the city name from geographic coordinates using reverse geocoding.
        /// </summary>
        /// <param name="latitude">Latitude coordinate</param>
        /// <param name="longitude">Longitude coordinate</param>
        /// <returns>City name or null if unable to determine</returns>
        public async Task<string> GetCityNameFromCoordinatesAsync(double latitude, double longitude)
        {
            try
            {
                var placemarks = await Geocoding.Default.GetPlacemarksAsync(latitude, longitude);
                var placemark = placemarks?.FirstOrDefault();

                if (placemark != null && !string.IsNullOrWhiteSpace(placemark.Locality))
                {
                    return placemark.Locality;
                }

                return null;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error in geocoding: {ex.Message}");
                throw new LocationServiceException("Could not determine city from your location.", ex);
            }
        }

        /// <summary>
        /// Gets the city name from the current device location.
        /// </summary>
        /// <returns>City name or null if unable to determine</returns>
        public async Task<string> GetCityFromCurrentLocationAsync()
        {
            var location = await GetCurrentLocationAsync();
            
            if (location == null)
            {
                return null;
            }

            return await GetCityNameFromCoordinatesAsync(location.Latitude, location.Longitude);
        }
    }

    /// <summary>
    /// Custom exception for location service errors.
    /// </summary>
    public class LocationServiceException : Exception
    {
        public LocationServiceException(string message) : base(message)
        {
        }

        public LocationServiceException(string message, Exception innerException) : base(message, innerException)
        {
        }
    }
}
