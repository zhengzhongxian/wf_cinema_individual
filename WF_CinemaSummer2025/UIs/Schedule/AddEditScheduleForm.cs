﻿using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using WF_CinemaSummer2025.Repositories;
using WF_CinemaSummer2025.Services;
using WF_CinemaSummer2025.UIs.Form_Helper;

namespace WF_CinemaSummer2025.UIs.Schedule
{
    public partial class AddEditScheduleForm : Form
    {
        private ScheduleService scheduleService;
        private schedule currentSchedule;
        private bool isEditMode;
        private List<movy> allMovies;
        private List<room> allRooms;
        private List<room> availableRooms;

        public AddEditScheduleForm()
        {
            InitializeComponent();
            scheduleService = new ScheduleService();
            isEditMode = false;
            InitializeForm();
        }

        public AddEditScheduleForm(schedule scheduleToEdit)
        {
            InitializeComponent();
            scheduleService = new ScheduleService();
            currentSchedule = scheduleToEdit;
            isEditMode = true;
            InitializeForm();
            LoadScheduleData();
        }

        private void InitializeForm()
        {
            this.Text = isEditMode ? "Chỉnh sửa lịch chiếu" : "Thêm lịch chiếu mới";
            lblTitle.Text = isEditMode ? "✏️ Chỉnh Sửa Lịch Chiếu" : "➕ Thêm Lịch Chiếu Mới";
            btnSave.Text = isEditMode ? "💾 Cập Nhật" : "💾 Thêm Mới";

            LoadMovies();
            LoadRooms();

            var now = DateTime.Now;
            var nextHour = new DateTime(now.Year, now.Month, now.Day, now.Hour + 1, 0, 0);
            dtpShowTime.Value = nextHour;
        }

        private void LoadMovies()
        {
            try
            {
                allMovies = scheduleService.GetAllMovies();
                cmbMovie.Items.Clear();
                cmbMovie.Items.Add("-- Chọn phim --");

                foreach (var movie in allMovies)
                {
                    cmbMovie.Items.Add(movie.movie_name);
                }

                cmbMovie.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                ErrorMessageForm.Show($"Lỗi khi tải danh sách phim: {ex.Message}", false);
            }
        }

        private void LoadRooms()
        {
            try
            {
                allRooms = scheduleService.GetAllActiveRooms();
            }
            catch (Exception ex)
            {
                ErrorMessageForm.Show($"Lỗi khi tải danh sách phòng: {ex.Message}", false);
            }
        }

        private void LoadScheduleData()
        {
            if (currentSchedule == null || allMovies == null) return;

            try
            {

                var movieIndex = allMovies.FindIndex(m => m.movie_id == currentSchedule.movie_id);
                if (movieIndex >= 0 && movieIndex + 1 < cmbMovie.Items.Count)
                {
                    cmbMovie.SelectedIndex = movieIndex + 1;
                }

                dtpShowTime.Value = currentSchedule.show_time;

                LoadAvailableRooms();

                if (availableRooms != null)
                {
                    var roomIndex = availableRooms.FindIndex(r => r.room_id == currentSchedule.room_id);
                    if (roomIndex >= 0 && roomIndex + 1 < cmbRoom.Items.Count)
                    {
                        cmbRoom.SelectedIndex = roomIndex + 1;
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorMessageForm.Show($"Lỗi khi tải dữ liệu lịch chiếu: {ex.Message}", false);
            }
        }

        private void cmbMovie_SelectedIndexChanged(object sender, EventArgs e)
        {

            if (cmbMovie.SelectedIndex > 0 && !isEditMode)
            {
                var selectedMovieName = cmbMovie.SelectedItem.ToString();
                var selectedMovie = allMovies.FirstOrDefault(m => m.movie_name == selectedMovieName);
                if (selectedMovie != null)
                {
                    var releaseDate = scheduleService.GetMovieReleaseDate(selectedMovie.movie_id);
                    var defaultTime = releaseDate.AddHours(19);

                    if (defaultTime <= DateTime.Now)
                    {
                        var now = DateTime.Now;
                        defaultTime = new DateTime(now.Year, now.Month, now.Day, now.Hour + 1, 0, 0);
                    }

                    dtpShowTime.Value = defaultTime;
                }
            }

            LoadAvailableRooms();
        }

        private void dtpShowTime_ValueChanged(object sender, EventArgs e)
        {
            LoadAvailableRooms();
        }

        private void LoadAvailableRooms()
        {
            cmbRoom.Items.Clear();
            cmbRoom.Items.Add("-- Chọn phòng --");
            cmbRoom.SelectedIndex = 0;

            if (cmbMovie.SelectedIndex <= 0) return;

            try
            {
                var selectedMovieName = cmbMovie.SelectedItem?.ToString();
                if (string.IsNullOrEmpty(selectedMovieName)) return;

                var selectedMovie = allMovies?.FirstOrDefault(m => m.movie_name == selectedMovieName);
                if (selectedMovie == null) return;

                var showTime = dtpShowTime.Value;
                var excludeScheduleId = isEditMode ? currentSchedule?.schedule_id : null;

                availableRooms = scheduleService.GetAvailableRooms(showTime, selectedMovie.movie_id, excludeScheduleId);

                if (availableRooms != null)
                {
                    foreach (var room in availableRooms)
                    {
                        cmbRoom.Items.Add($"{room.room_name} (Sức chứa: {room.capacity})");
                    }
                }

                var endTime = showTime.AddMinutes(selectedMovie.duration + 5);
                lblTimeInfo.Text = $"⏰ Thời gian chiếu: {showTime:HH:mm} - {endTime:HH:mm} " +
                   $"(Phim: {selectedMovie.duration} phút + 5 phút dọn dẹp)";
                lblTimeInfo.ForeColor = Color.FromArgb(39, 174, 96);

                var totalRooms = scheduleService.GetAllActiveRooms()?.Count ?? 0;

                if (availableRooms == null || !availableRooms.Any())
                {
                    lblRoomInfo.Text = $"⚠️ Không có phòng nào khả dụng trong khung giờ này!";
                    lblRoomInfo.ForeColor = Color.FromArgb(231, 76, 60);
                }
                else
                {
                    lblRoomInfo.Text = $"✓ Có {availableRooms.Count}/{totalRooms} phòng khả dụng";
                    lblRoomInfo.ForeColor = Color.FromArgb(39, 174, 96);
                }
            }
            catch (Exception ex)
            {
                ErrorMessageForm.Show($"Lỗi khi tải phòng khả dụng: {ex.Message}", false);
            }
        }

        private bool ValidateInput()
        {
            if (cmbMovie.SelectedIndex <= 0)
            {
                ErrorMessageForm.Show("Vui lòng chọn phim.", false);
                cmbMovie.Focus();
                return false;
            }

            if (cmbRoom.SelectedIndex <= 0)
            {
                ErrorMessageForm.Show("Vui lòng chọn phòng chiếu.", false);
                cmbRoom.Focus();
                return false;
            }

            if (dtpShowTime.Value <= DateTime.Now)
            {
                ErrorMessageForm.Show("Thời gian chiếu phải sau thời điểm hiện tại.", false);
                dtpShowTime.Focus();
                return false;
            }

            return true;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;

            try
            {
                var selectedMovieName = cmbMovie.SelectedItem?.ToString();
                if (string.IsNullOrEmpty(selectedMovieName)) return;

                var selectedMovie = allMovies?.FirstOrDefault(m => m.movie_name == selectedMovieName);
                if (selectedMovie == null) return;

                var selectedRoomIndex = cmbRoom.SelectedIndex - 1;
                if (selectedRoomIndex < 0 || availableRooms == null || selectedRoomIndex >= availableRooms.Count)
                {
                    ErrorMessageForm.Show("Vui lòng chọn phòng chiếu hợp lệ.", false);
                    return;
                }

                var selectedRoom = availableRooms[selectedRoomIndex];

                var schedule = new schedule
                {
                    movie_id = selectedMovie.movie_id,
                    room_id = selectedRoom.room_id,
                    show_time = dtpShowTime.Value
                };

                bool success;
                if (isEditMode)
                {
                    schedule.schedule_id = currentSchedule.schedule_id;
                    success = scheduleService.UpdateSchedule(schedule);
                }
                else
                {
                    success = scheduleService.AddSchedule(schedule);
                }

                if (success)
                {
                    var action = isEditMode ? "cập nhật" : "thêm";
                    ErrorMessageForm.Show($"✅ {char.ToUpper(action[0])}{action.Substring(1)} lịch chiếu thành công!", true);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    var action = isEditMode ? "cập nhật" : "thêm";
                    ErrorMessageForm.Show($"Lỗi khi {action} lịch chiếu!", false);
                }
            }
            catch (Exception ex)
            {
                ErrorMessageForm.Show($"Lỗi: {ex.Message}", false);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
