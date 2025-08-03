using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.IO;
using WF_CinemaSummer2025.Repositories;
using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using WF_CinemaSummer2025.Helpers;

namespace WF_CinemaSummer2025.Services
{
    public class MovieService
    {
        private demo_wfsummerEntities db;
        private readonly Cloudinary _cloudinary;

        public MovieService()
        {
            db = new demo_wfsummerEntities();

            // Use configuration from app.config via ConfigurationHelper
            var account = new Account(
                ConfigurationHelper.CloudinaryCloudName,
                ConfigurationHelper.CloudinaryApiKey,
                ConfigurationHelper.CloudinaryApiSecret
            );
            _cloudinary = new Cloudinary(account);
        }

        public List<movy> GetAllMovies()
        {
            try
            {
                return db.movies.Where(m => m.is_deleted != true)
                              .OrderByDescending(m => m.updated_at)
                              .ToList();
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi khi lấy danh sách phim: {ex.Message}");
            }
        }

        public (List<movy> movies, int totalRecords) GetMoviesWithPaging(int pageNumber, int pageSize, string searchText = "")
        {
            try
            {

                var query = db.movies.Where(m => m.is_deleted != true);

                if (!string.IsNullOrWhiteSpace(searchText))
                {
                    query = query.Where(m => m.movie_name.Contains(searchText));
                }

                int totalRecords = query.Count();

                var movies = query.OrderByDescending(m => m.updated_at)
                                 .Skip((pageNumber - 1) * pageSize)
                                 .Take(pageSize)
                                 .ToList();

                return (movies, totalRecords);
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi khi lấy danh sách phim với phân trang: {ex.Message}");
            }
        }

        //public movy GetMovieById(Guid movieId)
        //{
        //    try
        //    {
        //        return db.movies.FirstOrDefault(m => m.movie_id == movieId && m.is_deleted != true);
        //    }
        //    catch (Exception ex)
        //    {
        //        throw new Exception($"Lỗi khi lấy thông tin phim: {ex.Message}");
        //    }
        //}

        //public bool AddMovie(movy movie)
        //{
        //    try
        //    {
        //        db.movies.Add(movie);
        //        db.SaveChanges();
        //        return true;
        //    }
        //    catch (Exception ex)
        //    {
        //        throw new Exception($"Lỗi khi thêm phim: {ex.Message}");
        //    }
        //}

        //public bool UpdateMovie(movy movie)
        //{
        //    try
        //    {
        //        var existingMovie = db.movies.FirstOrDefault(m => m.movie_id == movie.movie_id);
        //        if (existingMovie == null)
        //            return false;

        //        existingMovie.movie_name = movie.movie_name;
        //        existingMovie.thumbnail_url = movie.thumbnail_url;
        //        existingMovie.thumbnail_public_id = movie.thumbnail_public_id;
        //        existingMovie.video_trailer_url = movie.video_trailer_url;
        //        existingMovie.video_public_id = movie.video_public_id;
        //        existingMovie.rate = movie.rate;
        //        existingMovie.duration = movie.duration;
        //        existingMovie.updated_at = DateTime.Now;

        //        db.SaveChanges();
        //        return true;
        //    }
        //    catch (Exception ex)
        //    {
        //        throw new Exception($"Lỗi khi cập nhật phim: {ex.Message}");
        //    }
        //}

        public bool SoftDeleteMovie(Guid movieId)
        {
            try
            {
                var movie = db.movies.FirstOrDefault(m => m.movie_id == movieId);
                if (movie == null)
                    return false;

                movie.is_deleted = true;
                movie.updated_at = DateTime.Now;

                db.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi khi xóa phim: {ex.Message}");
            }
        }

        //public List<movy> SearchMovies(string searchText)
        //{
        //    try
        //    {
        //        if (string.IsNullOrWhiteSpace(searchText))
        //            return GetAllMovies();

        //        return db.movies.Where(m => m.is_deleted != true && m.movie_name.Contains(searchText))
        //                      .OrderByDescending(m => m.updated_at)
        //                      .ToList();
        //    }
        //    catch (Exception ex)
        //    {
        //        throw new Exception($"Lỗi khi tìm kiếm phim: {ex.Message}");
        //    }
        //}

        public bool AddMovieWithRelatedData(movy movie, List<price> prices, List<movie_attributes> attributes, List<Guid> typeIds)
        {
            using (var transaction = db.Database.BeginTransaction())
            {

                try
                {

                    movie.movie_id = Guid.NewGuid();
                    movie.created_at = DateTime.Now;
                    movie.updated_at = DateTime.Now;
                    movie.is_deleted = false;

                    db.movies.Add(movie);

                    try
                    {
                        db.SaveChanges();

                        var savedMovie = db.movies.FirstOrDefault(m => m.movie_id == movie.movie_id);
                        if (savedMovie != null)
                        {
                        }
                        else
                        {
                        }
                    }
                    catch (Exception saveEx)
                    {
                        throw;
                    }

                    foreach (var price in prices)
                    {
                        price.price_id = Guid.NewGuid();
                        price.movie_id = movie.movie_id;
                        price.created_at = DateTime.Now;
                        price.updated_at = DateTime.Now;
                        db.prices.Add(price);
                    }

                    foreach (var attribute in attributes)
                    {
                        attribute.id = Guid.NewGuid();
                        attribute.movie_id = movie.movie_id;
                        attribute.created_at = DateTime.Now;
                        db.movie_attributes.Add(attribute);
                    }

                    foreach (var typeId in typeIds)
                    {
                        var movieType = new movie_types
                        {
                            id = Guid.NewGuid(),
                            movie_id = movie.movie_id,
                            type_id = typeId,
                            created_at = DateTime.Now
                        };
                        db.movie_types.Add(movieType);
                    }

                    db.SaveChanges();
                    transaction.Commit();
                    return true;
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    throw new Exception($"Lỗi khi thêm phim: {ex.Message}");
                }
            }
        }

        public List<type> GetAllTypes()
        {
            try
            {
                return db.types.OrderBy(t => t.type_name).ToList();
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi khi lấy danh sách loại phim: {ex.Message}");
            }
        }

        public List<price> GetPricesByMovieId(Guid movieId)
        {
            try
            {
                return db.prices.Where(p => p.movie_id == movieId)
                               .OrderByDescending(p => p.updated_at)
                               .ToList();
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi khi lấy danh sách giá vé: {ex.Message}");
            }
        }

        public List<movie_attributes> GetAttributesByMovieId(Guid movieId)
        {
            try
            {
                return db.movie_attributes.Where(a => a.movie_id == movieId)
                                         .OrderByDescending(a => a.created_at)
                                         .ToList();
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi khi lấy danh sách thuộc tính: {ex.Message}");
            }
        }

        public List<type> GetTypesByMovieId(Guid movieId)
        {
            try
            {
                return db.movie_types.Where(mt => mt.movie_id == movieId)
                                    .Select(mt => mt.type)
                                    .ToList();
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi khi lấy danh sách loại phim: {ex.Message}");
            }
        }

        //public int GetMovieCount()
        //{
        //    try
        //    {
        //        return db.movies.Count(m => m.is_deleted != true);
        //    }
        //    catch (Exception ex)
        //    {
        //        throw new Exception($"Lỗi khi lấy thống kê phim: {ex.Message}");
        //    }
        //}

        public bool AddType(type type)
        {
            try
            {
                db.types.Add(type);
                db.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi khi thêm loại phim: {ex.Message}");
            }
        }

        public bool UpdateType(type type)
        {
            try
            {
                var existingType = db.types.FirstOrDefault(t => t.type_id == type.type_id);
                if (existingType == null)
                    return false;

                existingType.type_name = type.type_name;
                existingType.updated_at = type.updated_at;

                db.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi khi cập nhật loại phim: {ex.Message}");
            }
        }

        public bool DeleteType(Guid typeId)
        {
            try
            {
                var type = db.types.FirstOrDefault(t => t.type_id == typeId);
                if (type == null)
                    return false;

                var movieTypes = db.movie_types.Where(mt => mt.type_id == typeId).ToList();
                db.movie_types.RemoveRange(movieTypes);

                db.types.Remove(type);
                db.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi khi xóa loại phim: {ex.Message}");
            }
        }

        public bool IsTypeInUse(Guid typeId)
        {
            try
            {
                return db.movie_types.Any(mt => mt.type_id == typeId);
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi khi kiểm tra loại phim: {ex.Message}");
            }
        }

        public bool UpdateMovieWithRelatedData(movy movie, List<price> prices, List<movie_attributes> attributes, List<Guid> typeIds)
        {
            if (movie == null || prices == null || attributes == null || typeIds == null)
                return false;

            using (var transaction = db.Database.BeginTransaction())
            {
                try
                {

                    var existingMovie = db.movies.FirstOrDefault(m => m.movie_id == movie.movie_id);
                    if (existingMovie == null)
                        return false;

                    db.Entry(existingMovie).CurrentValues.SetValues(new
                    {
                        movie.movie_name,
                        movie.thumbnail_url,
                        movie.thumbnail_public_id,
                        movie.video_trailer_url,
                        movie.video_public_id,
                        movie.rate,
                        movie.duration,
                        movie.release,
                        updated_at = DateTime.Now
                    });

                    var existingPrices = db.prices.Where(p => p.movie_id == movie.movie_id).ToList();
                    System.Diagnostics.Debug.WriteLine($"Removing {existingPrices.Count} existing prices for movie {movie.movie_id}");
                    db.prices.RemoveRange(existingPrices);

                    foreach (var price in prices)
                    {
                        var newPrice = new price
                        {
                            price_id = Guid.NewGuid(),
                            movie_id = movie.movie_id,
                            price_value = price.price_value,
                            is_vip = price.is_vip,
                            ticket_type_id = price.ticket_type_id, // ✅ Add missing field
                            created_at = DateTime.Now,
                            updated_at = DateTime.Now
                        };
                        db.prices.Add(newPrice);
                    }

                    var existingAttributes = db.movie_attributes.Where(a => a.movie_id == movie.movie_id).ToList();
                    System.Diagnostics.Debug.WriteLine($"Removing {existingAttributes.Count} existing attributes for movie {movie.movie_id}");
                    db.movie_attributes.RemoveRange(existingAttributes);

                    foreach (var attr in attributes)
                    {
                        var newAttr = new movie_attributes
                        {
                            id = Guid.NewGuid(),
                            movie_id = movie.movie_id,
                            attribute_name = attr.attribute_name,
                            attribute_value = attr.attribute_value,
                            created_at = DateTime.Now
                        };
                        db.movie_attributes.Add(newAttr);
                    }

                    var existingMovieTypes = db.movie_types.Where(mt => mt.movie_id == movie.movie_id);
                    db.movie_types.RemoveRange(existingMovieTypes);

                    foreach (var typeId in typeIds)
                    {
                        db.movie_types.Add(new movie_types
                        {
                            id = Guid.NewGuid(),
                            movie_id = movie.movie_id,
                            type_id = typeId,
                            created_at = DateTime.Now
                        });
                    }

                    db.SaveChanges();
                    transaction.Commit();
                    return true;
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    var innerEx = ex;
                    while (innerEx != null)
                    {
                        if (innerEx is System.Data.SqlClient.SqlException sqlEx)
                        {
                            if (sqlEx.Number == 2627) 
                            {
                                throw new Exception($"Lỗi trùng lặp dữ liệu: {sqlEx.Message}");
                            }
                            else if (sqlEx.Number == 2601)
                            {
                                throw new Exception($"Lỗi ràng buộc duy nhất: {sqlEx.Message}");
                            }
                        }
                        innerEx = innerEx.InnerException;
                    }

                    throw new Exception($"Lỗi khi cập nhật phim: {ex.Message}");
                }
            }
        }

        //public bool IsMovieNameExists(string movieName, Guid? excludeMovieId = null)
        //{
        //    try
        //    {
        //        var query = db.movies.Where(m => m.is_deleted != true && m.movie_name == movieName);

        //        if (excludeMovieId.HasValue)
        //        {
        //            query = query.Where(m => m.movie_id != excludeMovieId.Value);
        //        }

        //        return query.Any();
        //    }
        //    catch (Exception ex)
        //    {
        //        throw new Exception($"Lỗi khi kiểm tra tên phim: {ex.Message}");
        //    }
        //}

        public async Task<bool> DeleteImageFromCloudinary(string publicId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(publicId))
                    return true;

                var deleteParams = new DeletionParams(publicId)
                {
                    ResourceType = ResourceType.Image
                };

                var result = await _cloudinary.DestroyAsync(deleteParams);
                return result.Result == "ok";
            }
            catch (Exception ex)
            {

                return false;
            }
        }

        public async Task<bool> DeleteVideoFromCloudinary(string publicId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(publicId))
                    return true;

                var deleteParams = new DeletionParams(publicId)
                {
                    ResourceType = ResourceType.Video
                };

                var result = await _cloudinary.DestroyAsync(deleteParams);
                return result.Result == "ok";
            }
            catch (Exception ex)
            {

                return false;
            }
        }

        /// <summary>
        /// Upload image to Cloudinary
        /// </summary>
        /// <param name="imagePath">Local path to image file</param>
        /// <returns>Tuple containing success status, URL, public ID, and error message</returns>
        public async Task<(bool success, string url, string publicId, string error)> UploadImageToCloudinary(string imagePath)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(imagePath) || !File.Exists(imagePath))
                {
                    return (false, "", "", "File path is invalid or file does not exist");
                }

                var uploadParams = new ImageUploadParams()
                {
                    File = new FileDescription(Path.GetFileName(imagePath), imagePath),
                    Folder = "movie_images",
                    Transformation = new Transformation().Width(800).Height(600).Crop("fill")
                };

                var uploadResult = await _cloudinary.UploadAsync(uploadParams);

                if (uploadResult.StatusCode == System.Net.HttpStatusCode.OK)
                {
                    return (true, uploadResult.SecureUrl?.ToString() ?? uploadResult.Url?.ToString(), uploadResult.PublicId, "");
                }
                else
                {
                    return (false, "", "", $"Upload failed: {uploadResult.Error?.Message ?? "Unknown error"}");
                }
            }
            catch (Exception ex)
            {
                return (false, "", "", ex.Message);
            }
        }

        /// <summary>
        /// Upload video to Cloudinary
        /// </summary>
        /// <param name="videoPath">Local path to video file</param>
        /// <returns>Tuple containing success status, URL, public ID, and error message</returns>
        public async Task<(bool success, string url, string publicId, string error)> UploadVideoToCloudinary(string videoPath)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(videoPath) || !File.Exists(videoPath))
                {
                    return (false, "", "", "File path is invalid or file does not exist");
                }

                var uploadParams = new VideoUploadParams()
                {
                    File = new FileDescription(Path.GetFileName(videoPath), videoPath),
                    Folder = "movie_videos"
                };

                var uploadResult = await _cloudinary.UploadAsync(uploadParams);

                if (uploadResult.StatusCode == System.Net.HttpStatusCode.OK)
                {
                    return (true, uploadResult.SecureUrl?.ToString() ?? uploadResult.Url?.ToString(), uploadResult.PublicId, "");
                }
                else
                {
                    return (false, "", "", $"Upload failed: {uploadResult.Error?.Message ?? "Unknown error"}");
                }
            }
            catch (Exception ex)
            {
                return (false, "", "", ex.Message);
            }
        }

        public void Dispose()
        {
            db?.Dispose();
        }
    }
}
