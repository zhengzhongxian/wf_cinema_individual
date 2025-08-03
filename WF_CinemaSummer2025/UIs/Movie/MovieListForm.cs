﻿using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using System.Windows.Forms;
using CloudinaryDotNet;
using WF_CinemaSummer2025.Repositories;
using WF_CinemaSummer2025.Services;
using WF_CinemaSummer2025.UIs.Form_Helper;

namespace WF_CinemaSummer2025.UIs.Movie
{
    public partial class MovieListForm : Form
    {
        private MovieService movieService;
        private user currentUser;

private int currentPage = 1;
        private int pageSize = 12;
        private int totalRecords = 0;
        private int totalPages = 0;

private const int CARD_WIDTH = 363;
        private const int CARD_HEIGHT = 522;
        private const int CARD_MARGIN = 15;

private static readonly string DEFAULT_THUMBNAIL = "https://res.cloudinary.com/demo/image/upload/v1312461204/sample.jpg";

        public MovieListForm()
        {
            InitializeComponent();
        }

        public MovieListForm(user loggedInUser)
        {
            InitializeComponent();
            currentUser = loggedInUser; 
            movieService = new MovieService();

            InitializeUI();
            LoadMovieData();
        }

        private void InitializeUI()
        {

            cmbPageSize.Items.Clear();
            cmbPageSize.Items.AddRange(new object[] { 8, 12, 16, 24 });
            cmbPageSize.SelectedItem = pageSize;

UpdatePaginationControls();

FixWhiteSpaceIssue();

this.Resize += MovieListForm_Resize;
            AdjustFlowLayout();

txtSearch.TextChanged += TxtSearch_TextChanged;

SetupUIBasedOnRole();
        }

        private void SetupUIBasedOnRole()
        {

            btnAddMovie.Visible = (currentUser?.roleid == 0);
        }

        private void MovieListForm_Resize(object sender, EventArgs e)
        {

            AdjustFlowLayout();
        }

        private void FixWhiteSpaceIssue()
        {

            panelMain.Margin = new Padding(0);
            panelHeader.Margin = new Padding(0);
            panelControls.Margin = new Padding(0);
            flowLayoutPanelMovies.Margin = new Padding(0);

flowLayoutPanelMovies.Padding = new Padding(25, 0, 25, 15);

panelMain.SuspendLayout();
            panelMain.Controls.Clear();

panelMain.Controls.Add(flowLayoutPanelMovies);
            panelMain.Controls.Add(panelControls);
            panelMain.Controls.Add(panelHeader);

            panelMain.ResumeLayout(false);
        }

        private void AdjustFlowLayout()
        {

            int availableWidth = flowLayoutPanelMovies.Width;
            int cardsPerRow = Math.Max(1, availableWidth / (CARD_WIDTH + CARD_MARGIN));

int horizontalPadding = Math.Max(25, (availableWidth - (cardsPerRow * (CARD_WIDTH + CARD_MARGIN))) / 2);
            flowLayoutPanelMovies.Padding = new Padding(horizontalPadding, 0, horizontalPadding, 20);
        }

        private void LoadMovieData()
        {
            try
            {
                string searchText = txtSearch.Text.Trim();

                var result = movieService.GetMoviesWithPaging(currentPage, pageSize, searchText);
                DisplayMovieCards(result.movies);

                totalRecords = result.totalRecords;
                totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);

UpdatePaginationControls();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải dữ liệu phim: {ex.Message}", "Lỗi", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DisplayMovieCards(List<movy> movies)
        {

            flowLayoutPanelMovies.SuspendLayout();
            flowLayoutPanelMovies.Controls.Clear();

            foreach (var movie in movies)
            {
                var card = CreateMovieCard(movie);
                flowLayoutPanelMovies.Controls.Add(card);
            }

            flowLayoutPanelMovies.ResumeLayout(true);
            flowLayoutPanelMovies.PerformLayout();
        }

        private Guna.UI2.WinForms.Guna2Panel CreateMovieCard(movy movie)
        {

            var borderPanel = new Guna.UI2.WinForms.Guna2Panel
            {
                Size = new Size(CARD_WIDTH, CARD_HEIGHT),
                BorderRadius = 12,
                BorderThickness = 2,
                BorderColor = Color.White,
                ShadowDecoration = {
                    Enabled = true,
                    Depth = 6,
                    Color = Color.FromArgb(30, 0, 0, 0),
                    Shadow = new Padding(2, 2, 6, 6),
                    BorderRadius = 12
                },
                FillColor = Color.Transparent,
                Margin = new Padding(CARD_MARGIN),
                Tag = movie.movie_id,
                Cursor = Cursors.Hand
            };

var card = new Guna.UI2.WinForms.Guna2GradientPanel
            {
                Size = new Size(CARD_WIDTH - 4, CARD_HEIGHT - 4),
                Location = new Point(2, 2),
                BorderRadius = 10,
                FillColor = Color.FromArgb(44, 48, 52),
                FillColor2 = Color.FromArgb(33, 42, 57),
                GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical,
                Cursor = Cursors.Hand
            };

            borderPanel.Controls.Add(card);

var thumbnailPanel = new Guna.UI2.WinForms.Guna2Panel
            {
                Size = new Size(CARD_WIDTH - 30, 261),
                Location = new Point(15, 15),
                BorderRadius = 12,
                FillColor = Color.FromArgb(60, 60, 60)
            };

            var thumbnail = new PictureBox
            {
                Size = new Size(CARD_WIDTH - 30, 261),
                Location = new Point(0, 0),
                SizeMode = PictureBoxSizeMode.Zoom,
                Dock = DockStyle.Fill
            };

            thumbnailPanel.Controls.Add(thumbnail);

LoadThumbnailImage(thumbnail, movie.thumbnail_url);
            card.Controls.Add(thumbnailPanel);

var titleLabel = new Label
            {
                Text = movie.movie_name,
                Font = new Font("Be Vietnam Pro", 15, FontStyle.Bold),
                ForeColor = Color.FromArgb(193, 17, 25),
                Location = new Point(18, 290),
                Size = new Size(CARD_WIDTH - 36, 40),
                AutoEllipsis = true,
                TextAlign = ContentAlignment.MiddleLeft
            };
            card.Controls.Add(titleLabel);

var durationLabel = new Label
            {
                Text = $"🎬{movie.duration} phút",
                Font = new Font("Be Vietnam Pro", 11, FontStyle.Bold),
                ForeColor = Color.FromArgb(255, 105, 180),
                Location = new Point(18, 340),
                Size = new Size(CARD_WIDTH - 36, 26),
                TextAlign = ContentAlignment.MiddleLeft
            };
            card.Controls.Add(durationLabel);

string dateText;
            if (movie.release.HasValue)
            {
                dateText = $"📅 {movie.release.Value.ToString("dd/MM/yyyy")}";
            }
            else if (movie.created_at.HasValue)
            {

                dateText = $"📅 {movie.created_at.Value.ToString("dd/MM/yyyy")} (ước tính)";
            }
            else
            {
                dateText = "📅 N/A";
            }

            var dateLabel = new Label
            {
                Text = dateText,
                Font = new Font("Be Vietnam Pro SemiBold", 12, FontStyle.Bold),
                ForeColor = Color.FromArgb(52, 152, 219),
                Location = new Point(18, 370),
                Size = new Size(CARD_WIDTH - 36, 26),
                TextAlign = ContentAlignment.MiddleLeft
            };
            card.Controls.Add(dateLabel);

var ratingPanel = new Guna.UI2.WinForms.Guna2Panel
            {
                Size = new Size(145, 46),
                Location = new Point(18, 406),
                BorderRadius = 16,
                FillColor = movie.rate.HasValue && movie.rate > 0 ?
                    Color.FromArgb(241, 196, 15) : Color.FromArgb(149, 165, 166)
            };

            var ratingLabel = new Label
            {
                Text = movie.rate.HasValue && movie.rate > 0 ?
                    $"⭐ {movie.rate:F1}" : "⭐ N/A",
                Font = new Font("Be Vietnam Pro", 11, FontStyle.Bold),
                ForeColor = Color.White,
                Size = new Size(145, 46),
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Fill,
                AutoSize = false
            };

            ratingPanel.Controls.Add(ratingLabel);
            card.Controls.Add(ratingPanel);

var statusPanel = new Guna.UI2.WinForms.Guna2Panel
            {
                Size = new Size(180, 46),
                Location = new Point(CARD_WIDTH - 198, 406),
                BorderRadius = 16,
                FillColor = Color.FromArgb(193, 17, 25)
            };

            var statusLabel = new Label
            {
                Text = "🎬 Đang chiếu",
                Font = new Font("Be Vietnam Pro", 11, FontStyle.Bold),
                ForeColor = Color.White,
                Size = new Size(180, 46),
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Fill,
                AutoSize = false
            };

            statusPanel.Controls.Add(statusLabel);
            card.Controls.Add(statusPanel);

AddClickEventRecursively(borderPanel, movie);
            AddClickEventRecursively(card, movie);

if (currentUser?.roleid == 0)
            {
                var contextMenu = CreateMovieContextMenu(movie);
                borderPanel.ContextMenuStrip = contextMenu;
                card.ContextMenuStrip = contextMenu;
            }

borderPanel.MouseEnter += (sender, e) => {
                borderPanel.ShadowDecoration.Depth = 10;
            };

            borderPanel.MouseLeave += (sender, e) => {
                borderPanel.ShadowDecoration.Depth = 6;
            };

            card.MouseEnter += (sender, e) => {
                borderPanel.ShadowDecoration.Depth = 10;
            };

            card.MouseLeave += (sender, e) => {
                borderPanel.ShadowDecoration.Depth = 6;
            };

            return borderPanel;
        }

        private void AddClickEventRecursively(Control control, movy movie)
        {
            control.Click += (sender, e) => MovieCard_Click(movie);
            foreach (Control child in control.Controls)
            {
                AddClickEventRecursively(child, movie);
            }
        }

        private ContextMenuStrip CreateMovieContextMenu(movy movie)
        {
            var contextMenu = new ContextMenuStrip();
            contextMenu.Font = new Font("Be Vietnam Pro", 10F);

var editItem = new ToolStripMenuItem("✏️ Chỉnh sửa phim");
            editItem.Click += (sender, e) => MovieCard_Click(movie);
            contextMenu.Items.Add(editItem);

contextMenu.Items.Add(new ToolStripSeparator());

var deleteItem = new ToolStripMenuItem("🗑️ Xóa phim");
            deleteItem.ForeColor = Color.FromArgb(220, 53, 69);
            deleteItem.Click += (sender, e) => DeleteMovie_Click(movie);
            contextMenu.Items.Add(deleteItem);

            return contextMenu;
        }

        private async void LoadThumbnailImage(PictureBox pictureBox, string imageUrl)
        {
            try
            {
                if (string.IsNullOrEmpty(imageUrl))
                {
                    imageUrl = DEFAULT_THUMBNAIL;
                }

                using (WebClient webClient = new WebClient())
                {
                    byte[] data = await webClient.DownloadDataTaskAsync(imageUrl);
                    using (MemoryStream mem = new MemoryStream(data))
                    {
                        pictureBox.Image = Image.FromStream(mem);
                    }
                }
            }
            catch (Exception)
            {

                try
                {
                    using (WebClient webClient = new WebClient())
                    {
                        byte[] data = await webClient.DownloadDataTaskAsync(DEFAULT_THUMBNAIL);
                        using (MemoryStream mem = new MemoryStream(data))
                        {
                            pictureBox.Image = Image.FromStream(mem);
                        }
                    }
                }
                catch
                {

                    pictureBox.BackColor = Color.LightGray;
                    pictureBox.Image = null;
                }
            }
        }

        private void MovieCard_Click(movy movie)
        {

            if (currentUser?.roleid == 0)
            {

                var mainForm = this.FindForm() as MainForm;
                if (mainForm == null)
                {

                    Control parent = this.Parent;
                    while (parent != null && !(parent is MainForm))
                    {
                        parent = parent.Parent;
                    }
                    mainForm = parent as MainForm;
                }

                if (mainForm != null)
                {
                    mainForm.ShowUpdateMovieForm(movie);
                }
            }
            else
            {

                string movieInfo = $"🎬 {movie.movie_name}\n⏱️ Thời lượng: {movie.duration} phút\n⭐ Đánh giá: {movie.rate?.ToString() ?? "Chưa có"}";
                ErrorMessageForm.Show(movieInfo, true);
            }
        }

        private void DeleteMovie_Click(movy movie)
        {

            if (currentUser?.roleid != 0)
            {
                ErrorMessageForm.Show("Bạn không có quyền xóa phim!", false);
                return;
            }

var result = ConfirmDeleteForm.ShowDialog(movie.movie_name, "phim");

            if (result == DialogResult.OK)
            {
                try
                {
                    bool deleteSuccess = movieService.SoftDeleteMovie(movie.movie_id);
                    if (deleteSuccess)
                    {

                        ErrorMessageForm.Show($"✅ Xóa phim \"{movie.movie_name}\" thành công!", true);
                        LoadMovieData();
                    }
                    else
                    {
                        ErrorMessageForm.Show("Không tìm thấy phim cần xóa!", false);
                    }
                }
                catch (Exception ex)
                {
                    ErrorMessageForm.Show($"Lỗi khi xóa phim: {ex.Message}", false);
                }
            }
        }

        private void UpdatePaginationControls()
        {

            lblPageInfo.Text = $"Trang {currentPage} / {Math.Max(totalPages, 1)} (Tổng: {totalRecords} phim)";

btnFirstPage.Enabled = currentPage > 1;
            btnPrevPage.Enabled = currentPage > 1;
            btnNextPage.Enabled = currentPage < totalPages;
            btnLastPage.Enabled = currentPage < totalPages;

txtCurrentPage.Text = currentPage.ToString();
        }

private void btnFirstPage_Click(object sender, EventArgs e)
        {
            currentPage = 1;
            LoadMovieData();
        }

        private void btnPrevPage_Click(object sender, EventArgs e)
        {
            if (currentPage > 1)
            {
                currentPage--;
                LoadMovieData();
            }
        }

        private void btnNextPage_Click(object sender, EventArgs e)
        {
            if (currentPage < totalPages)
            {
                currentPage++;
                LoadMovieData();
            }
        }

        private void btnLastPage_Click(object sender, EventArgs e)
        {
            currentPage = totalPages;
            LoadMovieData();
        }

        private void txtCurrentPage_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                if (int.TryParse(txtCurrentPage.Text, out int pageNumber))
                {
                    if (pageNumber >= 1 && pageNumber <= totalPages)
                    {
                        currentPage = pageNumber;
                        LoadMovieData();
                    }
                    else
                    {
                        MessageBox.Show($"Số trang phải từ 1 đến {totalPages}!", "Thông báo", 
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtCurrentPage.Text = currentPage.ToString();
                    }
                }
                else
                {
                    txtCurrentPage.Text = currentPage.ToString();
                }
            }
        }

        private void cmbPageSize_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (int.TryParse(cmbPageSize.SelectedItem.ToString(), out int newPageSize))
            {
                pageSize = newPageSize;
                currentPage = 1;
                LoadMovieData();
            }
        }

        private void TxtSearch_TextChanged(object sender, EventArgs e)
        {

            currentPage = 1;
            LoadMovieData();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            LoadMovieData();
        }

        private void btnAddMovie_Click(object sender, EventArgs e)
        {

            var mainForm = this.FindForm() as MainForm;
            if (mainForm == null)
            {

                Control parent = this.Parent;
                while (parent != null && !(parent is MainForm))
                {
                    parent = parent.Parent;
                }
                mainForm = parent as MainForm;
            }

            if (mainForm != null)
            {
                mainForm.ShowAddMovieForm();
            }
        }

        public void Cleanup()
        {
            movieService?.Dispose();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            Cleanup();
            base.OnFormClosed(e);
        }

        private void MovieListForm_Load(object sender, EventArgs e)
        {
            guna2VScrollBar1.BindingContainer = flowLayoutPanelMovies;
            guna2VScrollBar1.AutoScroll = true;
        }
    }
}
