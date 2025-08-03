﻿using System;
using System.Collections.Generic;
using System.Linq;
using WF_CinemaSummer2025.Repositories;
using BCrypt.Net;
using System.Windows.Forms;

namespace WF_CinemaSummer2025.Services
{
    public class DatabaseSeeder
    {
        private demo_wfsummerEntities db;

        public DatabaseSeeder()
        {
            db = new demo_wfsummerEntities();
        }

        public void SeedUsers()
        {
            try
            {
                if (!db.Database.Exists())
                {
                    MessageBox.Show("Database không tồn tại hoặc không thể kết nối!", "Lỗi Database",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (db.users.Any())
                {
                    return;
                }

                var adminUser = new user
                {
                    user_id = "ADMIN001",
                    user_name = "admin",
                    password = BCrypt.Net.BCrypt.HashPassword("admin123"),
                    cccd = "123456789012",
                    roleid = 0,
                    isdeleted = false,
                    created_at = DateTime.Now
                };

                var staffUser = new user
                {
                    user_id = "STAFF001",
                    user_name = "staff",
                    password = BCrypt.Net.BCrypt.HashPassword("staff123"),
                    cccd = "987654321098",
                    roleid = 1,
                    isdeleted = false,
                    created_at = DateTime.Now
                };
                db.users.Add(adminUser);
                db.users.Add(staffUser);

                db.SaveChanges();

                MessageBox.Show("Dữ liệu mẫu đã được tạo!\n\nAdmin - Username: admin, Password: admin123\nStaff - Username: staff, Password: staff123",
                    "Seed Data", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tạo dữ liệu mẫu:\n{ex.Message}\n\nVui lòng kiểm tra kết nối database!",
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void SeedRooms()
        {
            try
            {
                if (db.rooms.Any())
                {
                    return;
                }

                var rooms = new List<room>
                {
                    new room
                    {
                        room_id = Guid.NewGuid(),
                        room_name = "Phòng A1",
                        description = "Phòng chiếu tiêu chuẩn với 100 ghế ngồi",
                        status = "Hoạt động",
                        capacity = 100,
                        created_at = DateTime.Now,
                        updated_at = DateTime.Now
                    },
                    new room
                    {
                        room_id = Guid.NewGuid(),
                        room_name = "Phòng A2",
                        description = "Phòng chiếu tiêu chuẩn với 120 ghế ngồi",
                        status = "Hoạt động",
                        capacity = 120,
                        created_at = DateTime.Now,
                        updated_at = DateTime.Now
                    },
                    new room
                    {
                        room_id = Guid.NewGuid(),
                        room_name = "Phòng VIP1",
                        description = "Phòng chiếu VIP với 80 ghế ngồi cao cấp",
                        status = "Hoạt động",
                        capacity = 80,
                        created_at = DateTime.Now,
                        updated_at = DateTime.Now
                    },
                    new room
                    {
                        room_id = Guid.NewGuid(),
                        room_name = "Phòng VIP2",
                        description = "Phòng chiếu VIP với 60 ghế ngồi cao cấp",
                        status = "Hoạt động",
                        capacity = 60,
                        created_at = DateTime.Now,
                        updated_at = DateTime.Now
                    },
                    new room
                    {
                        room_id = Guid.NewGuid(),
                        room_name = "Phòng B1",
                        description = "Phòng chiếu đang bảo trì",
                        status = "Bảo trì",
                        capacity = 90,
                        created_at = DateTime.Now,
                        updated_at = DateTime.Now
                    }
                };

                // Thêm vào database
                foreach (var room in rooms)
                {
                    db.rooms.Add(room);
                }

                db.SaveChanges();

                MessageBox.Show("Dữ liệu mẫu phòng chiếu đã được tạo!",
                    "Seed Data", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tạo dữ liệu mẫu phòng:\n{ex.Message}",
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void SeedMovies()
        {
            try
            {
                if (db.movies.Any())
                {
                    return; 
                }

                var movies = new List<movy>
                {
                    new movy
                    {
                        movie_id = Guid.NewGuid(),
                        movie_name = "Avengers: Endgame",
                        thumbnail_url = "https://res.cloudinary.com/demo/image/upload/v1574087330/avengers_endgame.jpg",
                        thumbnail_public_id = "avengers_endgame",
                        video_trailer_url = "https://www.youtube.com/watch?v=TcMBFSGVi1c",
                        video_public_id = "avengers_trailer",
                        duration = 181,
                        rate = 8.4m,
                        created_at = DateTime.Now.AddDays(-30),
                        updated_at = DateTime.Now.AddDays(-5),
                        is_deleted = false
                    },
                    new movy
                    {
                        movie_id = Guid.NewGuid(),
                        movie_name = "Spider-Man: No Way Home",
                        thumbnail_url = "https://res.cloudinary.com/demo/image/upload/v1574087330/spiderman_nwh.jpg",
                        thumbnail_public_id = "spiderman_nwh",
                        video_trailer_url = "https://www.youtube.com/watch?v=JfVOs4VSpmA",
                        video_public_id = "spiderman_trailer",
                        duration = 148,
                        rate = 8.2m,
                        created_at = DateTime.Now.AddDays(-25),
                        updated_at = DateTime.Now.AddDays(-3),
                        is_deleted = false
                    },
                    new movy
                    {
                        movie_id = Guid.NewGuid(),
                        movie_name = "Top Gun: Maverick",
                        thumbnail_url = "https://res.cloudinary.com/demo/image/upload/v1574087330/topgun_maverick.jpg",
                        thumbnail_public_id = "topgun_maverick",
                        video_trailer_url = "https://www.youtube.com/watch?v=qSqVVswa420",
                        video_public_id = "topgun_trailer",
                        duration = 130,
                        rate = 8.7m,
                        created_at = DateTime.Now.AddDays(-20),
                        updated_at = DateTime.Now.AddDays(-2),
                        is_deleted = false
                    },
                    new movy
                    {
                        movie_id = Guid.NewGuid(),
                        movie_name = "Black Panther: Wakanda Forever",
                        thumbnail_url = "https://res.cloudinary.com/demo/image/upload/v1574087330/black_panther_2.jpg",
                        thumbnail_public_id = "black_panther_2",
                        video_trailer_url = "https://www.youtube.com/watch?v=_Z3QKkl1WyM",
                        video_public_id = "black_panther_trailer",
                        duration = 161,
                        rate = 7.3m,
                        created_at = DateTime.Now.AddDays(-15),
                        updated_at = DateTime.Now.AddDays(-1),
                        is_deleted = false
                    },
                    new movy
                    {
                        movie_id = Guid.NewGuid(),
                        movie_name = "Avatar: The Way of Water",
                        thumbnail_url = "https://res.cloudinary.com/demo/image/upload/v1574087330/avatar_2.jpg",
                        thumbnail_public_id = "avatar_2",
                        video_trailer_url = "https://www.youtube.com/watch?v=d9MyW72ELq0",
                        video_public_id = "avatar_trailer",
                        duration = 192,
                        rate = 7.9m,
                        created_at = DateTime.Now.AddDays(-10),
                        updated_at = DateTime.Now,
                        is_deleted = false
                    }
                };

                // Thêm vào database
                foreach (var movie in movies)
                {
                    db.movies.Add(movie);
                }

                db.SaveChanges();

                System.Windows.Forms.MessageBox.Show("Dữ liệu mẫu phim đã được tạo!",
                    "Seed Data", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show($"Lỗi khi tạo dữ liệu mẫu phim:\n{ex.Message}",
                    "Lỗi", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Error);
            }
        }

        public void SeedAll()
        {
            SeedUsers();
            SeedRooms();
            SeedMovies();
        }

        public void Dispose()
        {
            db?.Dispose();
        }
    }
}
