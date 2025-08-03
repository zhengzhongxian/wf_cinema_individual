﻿using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using WF_CinemaSummer2025.Repositories;

namespace WF_CinemaSummer2025.Services
{
    public class ScheduleService
    {
        private readonly demo_wfsummerEntities context;

        public ScheduleService()
        {
            context = new demo_wfsummerEntities();
        }

        public List<schedule> GetAllSchedules()
        {
            return context.schedules
                .Include("movy")
                .Include("room")
                .OrderByDescending(s => s.updated_at ?? s.created_at)
                .ThenByDescending(s => s.show_time)
                .ToList();
        }

        public schedule GetScheduleById(Guid scheduleId)
        {
            return context.schedules
                .Include("movy")
                .Include("room")
                .FirstOrDefault(s => s.schedule_id == scheduleId);
        }

        public List<schedule> GetSchedulesByMovie(Guid movieId)
        {
            return context.schedules
                .Where(s => s.movie_id == movieId)
                .OrderBy(s => s.show_time)
                .ToList();
        }

        public List<schedule> GetSchedulesByRoom(Guid roomId)
        {
            return context.schedules
                .Where(s => s.room_id == roomId)
                .OrderBy(s => s.show_time)
                .ToList();
        }

        public List<room> GetAvailableRooms(DateTime showTime, Guid movieId, Guid? excludeScheduleId = null)
        {
            var movie = context.movies.FirstOrDefault(m => m.movie_id == movieId);
            if (movie == null)
            {
                return new List<room>();
            }

            var endTime = showTime.AddMinutes(movie.duration + 5);
            var allRooms = context.rooms
                .Where(r => r.isdeleted != true && r.status == "Hoạt động")
                .ToList();

            var availableRooms = new List<room>();

            foreach (var room in allRooms)
            {

                var roomSchedules = context.schedules
                    .Where(s => s.room_id == room.room_id)
                    .Where(s => excludeScheduleId == null || s.schedule_id != excludeScheduleId.Value)
                    .ToList();

                bool isAvailable = true;

                if (roomSchedules.Any())
                {
                    foreach (var schedule in roomSchedules)
                    {
                        var scheduleMovie = context.movies.FirstOrDefault(m => m.movie_id == schedule.movie_id);
                        if (scheduleMovie != null)
                        {
                            var scheduleStartTime = schedule.show_time;
                            var scheduleEndTime = schedule.show_time.AddMinutes(scheduleMovie.duration + 5);

                            bool hasOverlap = !(endTime <= scheduleStartTime || showTime >= scheduleEndTime);

                            if (hasOverlap)
                            {
                                isAvailable = false;
                                break;
                            }
                        }
                    }
                }

                if (isAvailable)
                {
                    availableRooms.Add(room);
                }
            }

            return availableRooms.OrderBy(r => r.room_name).ToList();
        }

        public bool AddSchedule(schedule newSchedule)
        {
            try
            {
                newSchedule.schedule_id = Guid.NewGuid();
                newSchedule.created_at = DateTime.Now;
                newSchedule.updated_at = DateTime.Now;

                context.schedules.Add(newSchedule);
                context.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool UpdateSchedule(schedule updatedSchedule)
        {
            try
            {

                var existingSchedule = context.schedules.FirstOrDefault(s => s.schedule_id == updatedSchedule.schedule_id);
                if (existingSchedule == null)
                {
                    return false;
                }

                existingSchedule.room_id = updatedSchedule.room_id;
                existingSchedule.movie_id = updatedSchedule.movie_id;
                existingSchedule.show_time = updatedSchedule.show_time;
                existingSchedule.updated_at = DateTime.Now;

                var changes = context.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public bool DeleteSchedule(Guid scheduleId)
        {
            try
            {
                var schedule = context.schedules.FirstOrDefault(s => s.schedule_id == scheduleId);
                if (schedule == null) return false;

                var hasTickets = context.tickets.Any(t => t.schedule_id == scheduleId);
                if (hasTickets)
                {
                    throw new InvalidOperationException("Không thể xóa lịch chiếu đã có vé được bán!");
                }

                context.schedules.Remove(schedule);
                context.SaveChanges();
                return true;
            }
            catch
            {
                throw;
            }
        }

        public List<movy> GetAllMovies()
        {
            return context.movies
                .Where(m => m.is_deleted != true)
                .OrderBy(m => m.movie_name)
                .ToList();
        }

        public DateTime GetMovieReleaseDate(Guid movieId)
        {
            var movie = context.movies.FirstOrDefault(m => m.movie_id == movieId);
            if (movie != null)
            {

                if (movie.release.HasValue)
                {
                    return movie.release.Value.Date;
                }

                else if (movie.created_at.HasValue)
                {
                    return movie.created_at.Value.Date;
                }
            }
            return DateTime.Now.Date;
        }

        public List<room> GetAllActiveRooms()
        {
            var allRooms = context.rooms.ToList();

            var activeRooms = context.rooms
                .Where(r => r.isdeleted != true && r.status == "Hoạt động")
                .OrderBy(r => r.room_name)
                .ToList();

            return activeRooms;
        }

        public bool IsValidScheduleTime(DateTime showTime, Guid movieId, Guid roomId, Guid? excludeScheduleId = null)
        {
            var availableRooms = GetAvailableRooms(showTime, movieId, excludeScheduleId);
            return availableRooms.Any(r => r.room_id == roomId);
        }

        public void Dispose()
        {
            context?.Dispose();
        }
    }
}

