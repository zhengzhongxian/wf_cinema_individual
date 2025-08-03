using System;
using System.Configuration;

namespace WF_CinemaSummer2025.Helpers
{
    public static class ConfigurationHelper
    {
        #region Cloudinary Configuration
        public static string CloudinaryCloudName => GetAppSetting("CloudinaryCloudName");
        public static string CloudinaryApiKey => GetAppSetting("CloudinaryApiKey");
        public static string CloudinaryApiSecret => GetAppSetting("CloudinaryApiSecret");
        #endregion

        #region PayOS Configuration
        public static string PayOSClientId => GetAppSetting("PayOSClientId");
        public static string PayOSApiKey => GetAppSetting("PayOSApiKey");
        public static string PayOSChecksumKey => GetAppSetting("PayOSChecksumKey");
        public static string PayOSBaseUrl => GetAppSetting("PayOSBaseUrl");
        #endregion

        #region File Upload Configuration
        public static long MaxImageSizeBytes => GetAppSettingAsLong("MaxImageSizeMB") * 1024 * 1024;
        public static long MaxVideoSizeBytes => GetAppSettingAsLong("MaxVideoSizeMB") * 1024 * 1024;
        #endregion

        #region Helper Methods
        private static string GetAppSetting(string key)
        {
            try
            {
                var value = ConfigurationManager.AppSettings[key];
                if (string.IsNullOrEmpty(value))
                {
                    throw new ConfigurationErrorsException($"Configuration key '{key}' is missing or empty in app.config");
                }
                return value;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error reading configuration key '{key}': {ex.Message}");
                throw;
            }
        }

        private static long GetAppSettingAsLong(string key)
        {
            var value = GetAppSetting(key);
            if (long.TryParse(value, out long result))
            {
                return result;
            }
            throw new ConfigurationErrorsException($"Configuration key '{key}' must be a valid number");
        }

        private static int GetAppSettingAsInt(string key)
        {
            var value = GetAppSetting(key);
            if (int.TryParse(value, out int result))
            {
                return result;
            }
            throw new ConfigurationErrorsException($"Configuration key '{key}' must be a valid integer");
        }

        private static bool GetAppSettingAsBool(string key)
        {
            var value = GetAppSetting(key);
            if (bool.TryParse(value, out bool result))
            {
                return result;
            }
            throw new ConfigurationErrorsException($"Configuration key '{key}' must be a valid boolean (true/false)");
        }
        #endregion

        #region Validation
        public static void ValidateConfiguration()
        {
            try
            {
                // Validate Cloudinary settings
                _ = CloudinaryCloudName;
                _ = CloudinaryApiKey;
                _ = CloudinaryApiSecret;

                // Validate PayOS settings
                _ = PayOSClientId;
                _ = PayOSApiKey;
                _ = PayOSChecksumKey;
                _ = PayOSBaseUrl;

                // Validate file upload settings
                _ = MaxImageSizeBytes;
                _ = MaxVideoSizeBytes;

                System.Diagnostics.Debug.WriteLine("Configuration validation successful");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Configuration validation failed: {ex.Message}");
                throw;
            }
        }
        #endregion
    }
}
