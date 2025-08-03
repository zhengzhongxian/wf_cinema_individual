using System;
using System.IO;
using System.Threading.Tasks;
using WF_CinemaSummer2025.Helpers;

namespace WF_CinemaSummer2025.Services
{
    /// <summary>
    /// Service xử lý upload ảnh lên Cloudinary
    /// </summary>
    public class CloudinaryService
    {
        private readonly string cloudName;
        private readonly string apiKey;
        private readonly string apiSecret;

        public CloudinaryService()
        {
            // Đọc config từ app.config
            cloudName = ConfigHelper.CloudinaryCloudName;
            apiKey = ConfigHelper.CloudinaryApiKey;
            apiSecret = ConfigHelper.CloudinaryApiSecret;

            // Kiểm tra cấu hình
            if (!ConfigHelper.IsCloudinaryConfigured)
            {
                throw new InvalidOperationException("Cloudinary chưa được cấu hình đầy đủ trong app.config");
            }

            System.Diagnostics.Debug.WriteLine($"CloudinaryService initialized - Cloud Name: {cloudName}");
        }

        /// <summary>
        /// Upload ảnh từ file path
        /// </summary>
        /// <param name="filePath">Đường dẫn file</param>
        /// <param name="folder">Thư mục trên Cloudinary (optional)</param>
        /// <param name="publicId">Public ID tùy chỉnh (optional)</param>
        /// <returns>URL ảnh đã upload</returns>
        public async Task<CloudinaryUploadResult> UploadImageAsync(string filePath, string folder = null, string publicId = null)
        {
            try
            {
                // Validate input
                if (string.IsNullOrEmpty(filePath))
                    throw new ArgumentException("File path không được để trống");

                if (!File.Exists(filePath))
                    throw new FileNotFoundException($"File không tồn tại: {filePath}");

                // Validate file type
                var extension = Path.GetExtension(filePath).ToLower();
                if (!IsValidImageExtension(extension))
                    throw new ArgumentException($"File type không được hỗ trợ: {extension}");

                // Generate public ID if not provided
                if (string.IsNullOrEmpty(publicId))
                {
                    publicId = GeneratePublicId(Path.GetFileNameWithoutExtension(filePath));
                }

                // Add folder prefix if provided
                if (!string.IsNullOrEmpty(folder))
                {
                    publicId = $"{folder}/{publicId}";
                }

                System.Diagnostics.Debug.WriteLine($"Uploading image to Cloudinary:");
                System.Diagnostics.Debug.WriteLine($"- File: {filePath}");
                System.Diagnostics.Debug.WriteLine($"- Public ID: {publicId}");
                System.Diagnostics.Debug.WriteLine($"- Cloud Name: {cloudName}");

                // TODO: Implement actual Cloudinary upload here
                // Đây là nơi bạn sẽ gọi Cloudinary API để upload ảnh

                // Mock response for testing
                var mockResult = new CloudinaryUploadResult
                {
                    PublicId = publicId,
                    Url = $"https://res.cloudinary.com/{cloudName}/image/upload/{publicId}.jpg",
                    SecureUrl = $"https://res.cloudinary.com/{cloudName}/image/upload/{publicId}.jpg",
                    Width = 800,
                    Height = 600,
                    Format = extension.TrimStart('.'),
                    Bytes = new FileInfo(filePath).Length,
                    Success = true,
                    Message = "Upload successful (mock)"
                };

                return await Task.FromResult(mockResult);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error uploading image: {ex.Message}");
                return new CloudinaryUploadResult
                {
                    Success = false,
                    Message = ex.Message
                };
            }
        }

        /// <summary>
        /// Upload ảnh từ byte array
        /// </summary>
        /// <param name="imageBytes">Byte array của ảnh</param>
        /// <param name="fileName">Tên file</param>
        /// <param name="folder">Thư mục trên Cloudinary (optional)</param>
        /// <returns>URL ảnh đã upload</returns>
        public async Task<CloudinaryUploadResult> UploadImageAsync(byte[] imageBytes, string fileName, string folder = null)
        {
            try
            {
                // Validate input
                if (imageBytes == null || imageBytes.Length == 0)
                    throw new ArgumentException("Image bytes không được để trống");

                if (string.IsNullOrEmpty(fileName))
                    throw new ArgumentException("File name không được để trống");

                // Create temp file
                var tempPath = Path.GetTempFileName();
                await File.WriteAllBytesAsync(tempPath, imageBytes);

                try
                {
                    // Upload using file path method
                    var result = await UploadImageAsync(tempPath, folder, Path.GetFileNameWithoutExtension(fileName));
                    return result;
                }
                finally
                {
                    // Clean up temp file
                    if (File.Exists(tempPath))
                        File.Delete(tempPath);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error uploading image from bytes: {ex.Message}");
                return new CloudinaryUploadResult
                {
                    Success = false,
                    Message = ex.Message
                };
            }
        }

        /// <summary>
        /// Xóa ảnh trên Cloudinary
        /// </summary>
        /// <param name="publicId">Public ID của ảnh</param>
        /// <returns>Kết quả xóa</returns>
        public async Task<bool> DeleteImageAsync(string publicId)
        {
            try
            {
                if (string.IsNullOrEmpty(publicId))
                    throw new ArgumentException("Public ID không được để trống");

                System.Diagnostics.Debug.WriteLine($"Deleting image from Cloudinary: {publicId}");

                // TODO: Implement actual Cloudinary delete here
                return await Task.FromResult(true);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error deleting image: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Tạo URL với transformation
        /// </summary>
        /// <param name="publicId">Public ID của ảnh</param>
        /// <param name="width">Chiều rộng</param>
        /// <param name="height">Chiều cao</param>
        /// <param name="crop">Kiểu crop</param>
        /// <returns>URL với transformation</returns>
        public string GetTransformedUrl(string publicId, int? width = null, int? height = null, string crop = "fill")
        {
            if (string.IsNullOrEmpty(publicId))
                return string.Empty;

            var baseUrl = $"https://res.cloudinary.com/{cloudName}/image/upload";
            var transformations = new System.Collections.Generic.List<string>();

            if (width.HasValue)
                transformations.Add($"w_{width.Value}");

            if (height.HasValue)
                transformations.Add($"h_{height.Value}");

            if (!string.IsNullOrEmpty(crop))
                transformations.Add($"c_{crop}");

            var transformationString = transformations.Count > 0 ? string.Join(",", transformations) + "/" : "";
            return $"{baseUrl}/{transformationString}{publicId}";
        }

        #region Private Methods

        /// <summary>
        /// Kiểm tra extension có hợp lệ không
        /// </summary>
        private bool IsValidImageExtension(string extension)
        {
            var validExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".bmp", ".webp" };
            return Array.Exists(validExtensions, ext => ext.Equals(extension, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// Tạo public ID duy nhất
        /// </summary>
        private string GeneratePublicId(string baseName)
        {
            var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            var cleanBaseName = System.Text.RegularExpressions.Regex.Replace(baseName, @"[^a-zA-Z0-9_-]", "");
            return $"{cleanBaseName}_{timestamp}";
        }

        #endregion
    }

    /// <summary>
    /// Model kết quả upload Cloudinary
    /// </summary>
    public class CloudinaryUploadResult
    {
        public string PublicId { get; set; }
        public string Url { get; set; }
        public string SecureUrl { get; set; }
        public int Width { get; set; }
        public int Height { get; set; }
        public string Format { get; set; }
        public long Bytes { get; set; }
        public bool Success { get; set; }
        public string Message { get; set; }
    }
}
