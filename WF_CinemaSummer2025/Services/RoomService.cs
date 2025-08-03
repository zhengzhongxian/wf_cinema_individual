﻿using System;
using System.Collections.Generic;
using System.Linq;
using WF_CinemaSummer2025.Repositories;

namespace WF_CinemaSummer2025.Services
{
    public class RoomService
    {
        private demo_wfsummerEntities db;

        public RoomService()
        {
            db = new demo_wfsummerEntities();
        }

        public List<room> GetAllRooms()
        {
            try
            {
                return db.rooms.Where(r => r.isdeleted != true)
                              .OrderBy(r => r.room_name)
                              .ToList();
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi khi lấy danh sách phòng: {ex.Message}");
            }
        }

        public (List<room> rooms, int totalRecords) GetRoomsWithPaging(int pageNumber, int pageSize, string searchText = "", string statusFilter = "")
        {
            try
            {
                var query = db.rooms.Where(r => r.isdeleted != true);

                if (!string.IsNullOrWhiteSpace(searchText))
                {
                    searchText = searchText.ToLower();
                    query = query.Where(r => r.room_name.ToLower().Contains(searchText) ||
                                           (r.description != null && r.description.ToLower().Contains(searchText)));
                }

                if (!string.IsNullOrWhiteSpace(statusFilter) && statusFilter != "Tất cả")
                {
                    query = query.Where(r => r.status == statusFilter);
                }

                int totalRecords = query.Count();

                var rooms = query.OrderByDescending(r => r.updated_at)
                                .Skip((pageNumber - 1) * pageSize)
                                .Take(pageSize)
                                .ToList();

                return (rooms, totalRecords);
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi khi lấy danh sách phòng với phân trang: {ex.Message}");
            }
        }


        public bool AddRoomWithSections(room newRoom, List<room_sections> sections)
        {
            using (var transaction = db.Database.BeginTransaction())
            {
                try
                {
                    db.rooms.Add(newRoom);
                    db.SaveChanges();

                    foreach (var section in sections)
                    {
                        section.room_id = newRoom.room_id;
                        section.created_at = DateTime.Now;
                        section.updated_at = DateTime.Now;
                        db.room_sections.Add(section);
                    }

                    db.SaveChanges();
                    transaction.Commit();
                    return true;
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    return false;
                }
            }
        }

        public bool UpdateRoom(room room)
        {
            try
            {
                var existingRoom = db.rooms.FirstOrDefault(r => r.room_id == room.room_id);
                if (existingRoom == null)
                    return false;

                existingRoom.room_name = room.room_name;
                existingRoom.description = room.description;
                existingRoom.status = room.status;
                existingRoom.capacity = room.capacity;
                existingRoom.updated_at = DateTime.Now;

                db.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi khi cập nhật phòng: {ex.Message}");
            }
        }

        public bool UpdateRoomWithSections(room room, List<room_sections> sections)
        {
            using (var transaction = db.Database.BeginTransaction())
            {
                try
                {
                    var existingRoom = db.rooms.FirstOrDefault(r => r.room_id == room.room_id);
                    if (existingRoom == null)
                        return false;

                    existingRoom.room_name = room.room_name?.Trim();
                    existingRoom.description = room.description?.Trim();
                    existingRoom.capacity = room.capacity;
                    existingRoom.updated_at = DateTime.Now;
                    existingRoom.status = string.IsNullOrWhiteSpace(room.status) ? "Hoạt động" : room.status.Trim();

                    var existingSections = db.room_sections.Where(s => s.room_id == room.room_id).ToList();

                    foreach (var section in sections)
                    {
                        if (string.IsNullOrWhiteSpace(section.section_name))
                            throw new Exception("Section name cannot be empty");

                        if (section.num_rows <= 0 || section.seat_per_row <= 0)
                            throw new Exception($"Section {section.section_name} must have at least 1 row and 1 seat per row");

                        section.room_id = room.room_id;
                        section.updated_at = DateTime.Now;
                        section.created_at = section.created_at ?? DateTime.Now;

                        if (section.row_num_vip.HasValue && section.row_num_vip < 0)
                            section.row_num_vip = 0;

                        if (section.start_row_num_vip.HasValue && section.start_row_num_vip < 1)
                            section.start_row_num_vip = 1;

                        var existingSection = existingSections.FirstOrDefault(s => s.section_id == section.section_id);

                        if (existingSection != null)
                        {
                            existingSection.section_name = section.section_name;
                            existingSection.num_rows = section.num_rows;
                            existingSection.seat_per_row = section.seat_per_row;
                            existingSection.row_num_vip = section.row_num_vip;
                            existingSection.start_row_num_vip = section.start_row_num_vip;
                            existingSection.updated_at = DateTime.Now;
                        }
                        else
                        {
                            section.section_id = Guid.NewGuid();
                            db.room_sections.Add(section);
                        }
                    }

                    var sectionsToRemove = existingSections.Where(es => !sections.Any(s => s.section_id == es.section_id)).ToList();
                    if (sectionsToRemove.Any())
                    {
                        db.room_sections.RemoveRange(sectionsToRemove);
                    }

                    db.SaveChanges();
                    transaction.Commit();
                    return true;
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    LogErrorDetails(ex);
                    throw new Exception($"Lỗi khi cập nhật phòng và sections: {ex.Message}\nChi tiết: {ex.InnerException?.Message}");
                }
            }
        }

        private void LogErrorDetails(Exception ex)
        {
        }

        public List<room_sections> GetRoomSections(Guid roomId)
        {
            try
            {
                return db.room_sections.Where(s => s.room_id == roomId)
                                     .OrderBy(s => s.created_at)
                                     .ToList();
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi khi lấy danh sách sections: {ex.Message}");
            }
        }

        public bool IsRoomNameExists(string roomName, Guid excludeRoomId)
        {
            return db.rooms.Any(r => r.room_name.ToLower() == roomName.ToLower() && r.room_id != excludeRoomId);
        }

        public bool DeleteRoom(Guid roomId)
        {
            try
            {
                var room = db.rooms.FirstOrDefault(r => r.room_id == roomId);
                if (room == null)
                    return false;

                var hasSchedules = db.schedules.Any(s => s.room_id == roomId);
                if (hasSchedules)
                {
                    throw new Exception("Không thể xóa phòng đang có lịch chiếu!");
                }

                db.rooms.Remove(room);
                db.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi khi xóa phòng: {ex.Message}");
            }
        }

        public bool IsRoomNameExists(string roomName, Guid? excludeRoomId = null)
        {
            try
            {
                var query = db.rooms.Where(r => r.room_name.ToLower() == roomName.ToLower());

                if (excludeRoomId.HasValue)
                {
                    query = query.Where(r => r.room_id != excludeRoomId.Value);
                }

                return query.Any();
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi khi kiểm tra tên phòng: {ex.Message}");
            }
        }

        public Dictionary<string, int> GetRoomStatistics()
        {
            try
            {
                return db.rooms.GroupBy(r => r.status)
                              .ToDictionary(g => g.Key, g => g.Count());
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi khi lấy thống kê phòng: {ex.Message}");
            }
        }

        public bool SoftDeleteRoom(Guid roomId)
        {
            try
            {
                var room = db.rooms.FirstOrDefault(r => r.room_id == roomId);
                if (room == null)
                {
                    return false;
                }

                room.isdeleted = true;
                room.updated_at = DateTime.Now;
                room.status = "Ngưng hoạt động";

                db.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi khi xóa phòng: {ex.Message}");
            }
        }

        public void Dispose()
        {
            db?.Dispose();
        }
    }
}
