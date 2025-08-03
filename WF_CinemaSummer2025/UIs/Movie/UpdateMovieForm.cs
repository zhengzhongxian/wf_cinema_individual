using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using WF_CinemaSummer2025.Services;
using WF_CinemaSummer2025.Repositories;
using WF_CinemaSummer2025.UIs.Form_Helper;
using WF_CinemaSummer2025.Helpers;
using System.Globalization;
using System.Runtime.InteropServices;

namespace WF_CinemaSummer2025.UIs.Movie
{
    public partial class UpdateMovieForm : Form
    {
        private MovieService movieService;

        private List<price> moviePrices;
        private List<movie_attributes> movieAttributes;
        private List<type> allTypes;
        private List<Guid> selectedTypeIds;
        private MainForm parentForm;
        private movy currentMovie;

        private string selectedImagePath = "";
        private string selectedVideoPath = "";

        private bool isNewImageSelected = false;
        private bool isNewVideoSelected = false;

        public UpdateMovieForm(MainForm parent, movy movie)
        {
            InitializeComponent();
            parentForm = parent;
            currentMovie = movie;
            movieService = new MovieService();
            moviePrices = new List<price>();
            movieAttributes = new List<movie_attributes>();
            selectedTypeIds = new List<Guid>();

            InitializeForm();
            LoadMovieData();
        }

        private void InitializeForm()
        {

            this.WindowState = FormWindowState.Maximized;
            this.FormBorderStyle = FormBorderStyle.None;

            InitializePriceDataGrid();
            InitializeAttributeDataGrid();

            InitializeImageUpload();

            LoadMovieTypes();
            LoadCurrentMovieTypes();

            txtDuration.KeyPress += TxtDuration_KeyPress;
            txtRating.KeyPress += TxtRating_KeyPress;

            txtDuration.PlaceholderText = "Nhập số phút (1-600)";
            txtRating.PlaceholderText = "Nhập điểm (0.0-10.0)";

            dtpReleaseDate.Enabled = true;
            dtpReleaseDate.Visible = true;
        }

        private void LoadMovieData()
        {
            try
            {

                txtMovieName.Text = currentMovie.movie_name;
                txtDuration.Text = currentMovie.duration.ToString();
                txtRating.Text = currentMovie.rate?.ToString() ?? "";

                DateTime releaseDate;
                if (currentMovie.release.HasValue)
                {
                    releaseDate = currentMovie.release.Value.Date;
                }
                else if (currentMovie.created_at.HasValue)
                {

                    releaseDate = currentMovie.created_at.Value.Date;
                }
                else
                {
                    releaseDate = DateTime.Now.Date;
                }

                dtpReleaseDate.Value = releaseDate;

                if (!string.IsNullOrEmpty(currentMovie.thumbnail_url))
                {
                    LoadImageFromUrl(currentMovie.thumbnail_url);
                }

                if (!string.IsNullOrEmpty(currentMovie.video_trailer_url))
                {
                    lblVideoInfo.Text = "Video đã có";
                    btnSelectVideo.Text = "✅ Đã có video";
                    lblVideoInfo.Text = "Video Ä‘Ã£ cÃ³";
                    btnSelectVideo.Text = "âœ… ÄÃ£ cÃ³ video";
                    btnSelectVideo.FillColor = Color.FromArgb(46, 204, 113);
                    btnSelectVideo.FillColor2 = Color.FromArgb(39, 174, 96);
                }

                var existingPrices = movieService.GetPricesByMovieId(currentMovie.movie_id);
                moviePrices.Clear();
                moviePrices.AddRange(existingPrices);
                RefreshPriceGrid();

                var existingAttributes = movieService.GetAttributesByMovieId(currentMovie.movie_id);        
                movieAttributes.Clear();
                movieAttributes.AddRange(existingAttributes);
                RefreshAttributeGrid();

                var existingTypes = movieService.GetTypesByMovieId(currentMovie.movie_id);
                selectedTypeIds.Clear();
                selectedTypeIds.AddRange(existingTypes.Select(t => t.type_id));
            }
            catch (Exception ex)
            {
                ErrorMessageForm.Show($"Lá»—i khi táº£i dá»¯ liá»‡u phim: {ex.Message}", false);
            }
        }

        private async void LoadImageFromUrl(string imageUrl)
        {
            try
            {
                using (var webClient = new System.Net.WebClient())
                {
                    byte[] imageBytes = await webClient.DownloadDataTaskAsync(imageUrl);
                    using (var ms = new MemoryStream(imageBytes))
                    {
                        picImagePreview.Image = new Bitmap(ms);
                        picImagePreview.Visible = true;
                        lblImageInfo.Visible = false;
                        btnSelectImage.Text = "✅ Đã có ảnh";
                        btnSelectImage.FillColor = Color.FromArgb(46, 204, 113);
                        btnSelectImage.FillColor2 = Color.FromArgb(39, 174, 96);
                    }
                }
            }
            catch (Exception ex)
            {
                lblImageInfo.Text = "Không thể tải ảnh";
            }
        }

        private void InitializePriceDataGrid()
        {
            ApplyModernDataGridViewStyle(dgvPrices);

            var ticketTypeColumn = new DataGridViewTextBoxColumn
            {
                Name = "TicketType",
                HeaderText = "🎫 Loại Vé",
                DataPropertyName = "TicketTypeDisplay",
                Width = 180,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Font = new Font("Be Vietnam Pro", 11F, FontStyle.Bold),
                    ForeColor = Color.FromArgb(52, 152, 219),
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                }
            };
            dgvPrices.Columns.Add(ticketTypeColumn);

            var seatTypeColumn = new DataGridViewTextBoxColumn
            {
                Name = "SeatType",
                HeaderText = "💺 Loại Ghế",
                DataPropertyName = "SeatTypeDisplay",
                Width = 144,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                    ForeColor = Color.FromArgb(155, 89, 182),
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                }
            };
            dgvPrices.Columns.Add(seatTypeColumn);

            var priceColumn = new DataGridViewTextBoxColumn
            {
                Name = "Price",
                HeaderText = "💰 Giá (VNĐ)",
                DataPropertyName = "PriceDisplay",
                Width = 180,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Font = new Font("Be Vietnam Pro", 11F, FontStyle.Bold),
                    ForeColor = Color.FromArgb(46, 204, 113),
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                }
            };
            dgvPrices.Columns.Add(priceColumn);
        }

        private void InitializeAttributeDataGrid()
        {
            ApplyModernDataGridViewStyle(dgvAttributes);

            var attributeNameColumn = new DataGridViewTextBoxColumn
            {
                Name = "AttributeName",
                HeaderText = "🏷️ Tên Thuộc Tính",
                DataPropertyName = "attribute_name",
                Width = 240,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Font = new Font("Be Vietnam Pro", 10F, FontStyle.Bold),
                    ForeColor = Color.FromArgb(230, 126, 34),
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                }
            };
            dgvAttributes.Columns.Add(attributeNameColumn);

            var attributeValueColumn = new DataGridViewTextBoxColumn
            {
                Name = "AttributeValue",
                HeaderText = "📝 Giá Trị",
                DataPropertyName = "attribute_value",
                Width = 240,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Font = new Font("Be Vietnam Pro", 10F),
                    ForeColor = Color.FromArgb(149, 165, 166),
                    Alignment = DataGridViewContentAlignment.MiddleLeft
                }
            };
            dgvAttributes.Columns.Add(attributeValueColumn);
        }

        private void InitializeImageUpload()
        {
            if (lblImageInfo == null)
            {
                lblImageInfo = new Label();
                panelImagePreview.Controls.Add(lblImageInfo);
            }

            lblImageInfo.Text = "Chưa chọn ảnh";
            lblImageInfo.TextAlign = ContentAlignment.MiddleCenter;
            lblImageInfo.Dock = DockStyle.Fill;
            lblImageInfo.ForeColor = Color.Gray;
            lblImageInfo.Font = new Font("Segoe UI", 7F);

            if (picImagePreview != null)
            {
                picImagePreview.Visible = false;
            }
        }

        private void LoadMovieTypes()
        {
            try
            {
                allTypes = movieService.GetAllTypes();

                cmbTypes.Items.Clear();
                cmbTypes.Items.Add("-- Chọn loại phim --");

                foreach (var type in allTypes)
                {
                    cmbTypes.Items.Add(type.type_name);
                }

                cmbTypes.SelectedIndex = 0;

                SetupTypesDataGridView();

                RefreshSelectedTypesDisplay();
            }
            catch (Exception ex)
            {
                ErrorMessageForm.Show($"Lỗi khi tải danh sách loại phim: {ex.Message}", false);
            }
        }

        private void SetupTypesDataGridView()
        {
            dgvTypes.Columns.Clear();

            ApplyModernDataGridViewStyle(dgvTypes);

            var typeNameColumn = new DataGridViewTextBoxColumn
            {
                Name = "TypeName",
                HeaderText = "🎭 Tên Loại Phim",
                Width = 300,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Font = new Font("Be Vietnam Pro", 11F, FontStyle.Bold),
                    ForeColor = Color.FromArgb(231, 76, 60),
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                }
            };
            dgvTypes.Columns.Add(typeNameColumn);

            var createdAtColumn = new DataGridViewTextBoxColumn
            {
                Name = "CreatedAt",
                HeaderText = "📅 Ngày Thêm",
                Width = 200,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Font = new Font("Be Vietnam Pro", 9F),
                    ForeColor = Color.FromArgb(149, 165, 166),
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                }
            };
            dgvTypes.Columns.Add(createdAtColumn);
        }

        private void ApplyModernDataGridViewStyle(Guna.UI2.WinForms.Guna2DataGridView dgv)
        {
            dgv.BackgroundColor = Color.FromArgb(15, 16, 18);
            dgv.GridColor = Color.FromArgb(45, 45, 48);
            dgv.BorderStyle = BorderStyle.None;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.RowHeadersVisible = false;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.ReadOnly = true;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(15, 16, 18);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Be Vietnam Pro", 11F, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv.ColumnHeadersHeight = 60;
            dgv.EnableHeadersVisualStyles = false;

            dgv.DefaultCellStyle.BackColor = Color.FromArgb(25, 26, 28);
            dgv.DefaultCellStyle.ForeColor = Color.White;
            dgv.DefaultCellStyle.Font = new Font("Be Vietnam Pro", 10F);
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(70, 70, 70);
            dgv.DefaultCellStyle.SelectionForeColor = Color.White;
            dgv.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv.RowTemplate.Height = 50;

            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(30, 31, 33);
            dgv.AlternatingRowsDefaultCellStyle.ForeColor = Color.White;
            dgv.AlternatingRowsDefaultCellStyle.SelectionBackColor = Color.FromArgb(70, 70, 70);
            dgv.AlternatingRowsDefaultCellStyle.SelectionForeColor = Color.White;

            dgv.ScrollBars = ScrollBars.None;

            dgv.CellMouseEnter += (sender, e) => {
                if (e.RowIndex >= 0)
                {
                    dgv.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.FromArgb(60, 60, 60);
                }
            };

            dgv.CellMouseLeave += (sender, e) => {
                if (e.RowIndex >= 0)
                {
                    if (e.RowIndex % 2 == 0)
                        dgv.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.FromArgb(25, 26, 28);
                    else
                        dgv.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.FromArgb(30, 31, 33);
                }
            };
        }

        private void LoadCurrentMovieTypes()
        {
            try
            {
                var currentTypes = movieService.GetTypesByMovieId(currentMovie.movie_id);
                selectedTypeIds.Clear();
                selectedTypeIds.AddRange(currentTypes.Select(t => t.type_id));
                RefreshSelectedTypesDisplay();
            }
            catch (Exception ex)
            {
                ErrorMessageForm.Show($"Lỗi khi tải loại phim hiện tại: {ex.Message}", false);
            }
        }

        private void RefreshSelectedTypesDisplay()
        {
            dgvTypes.Rows.Clear();

            foreach (var typeId in selectedTypeIds)
            {
                var type = allTypes.FirstOrDefault(t => t.type_id == typeId);
                if (type != null)
                {
                    dgvTypes.Rows.Add(type.type_name, type.created_at?.ToString("dd/MM/yyyy HH:mm") ?? "N/A");
                }
            }
        }

        private void RefreshPriceGrid()
        {
            var displayPrices = moviePrices.Select(p => new
            {
                TicketTypeDisplay = GetTicketTypeDisplay(p.ticket_type_id),
                SeatTypeDisplay = p.is_vip ? "VIP" : "Thường",
                PriceDisplay = p.price_value.ToString("N0", CultureInfo.GetCultureInfo("vi-VN"))
            }).ToList();

            dgvPrices.DataSource = displayPrices;
        }

        private void RefreshAttributeGrid()
        {
            var displayAttributes = movieAttributes.Select(attr => new
            {
                attribute_name = attr.attribute_name,
                attribute_value = attr.attribute_value
            }).ToList();

            dgvAttributes.DataSource = displayAttributes;
        }

        private string GetTicketTypeDisplay(int ticketTypeId)
        {
            switch (ticketTypeId)
            {
                case 0: return "Trẻ em";
                case 1: return "Học sinh";
                case 2: return "Người lớn";
                default: return "Không xác định";
            }
        }

        private void TxtDuration_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void TxtRating_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
            {
                e.Handled = true;
            }

            if (e.KeyChar == '.' && (sender as TextBox).Text.IndexOf('.') > -1)
            {
                e.Handled = true;
            }
        }

        private string FormatFileSize(long bytes)
        {
            string[] sizes = { "B", "KB", "MB", "GB" };
            double len = bytes;
            int order = 0;
            while (len >= 1024 && order < sizes.Length - 1)
            {
                order++;
                len = len / 1024;
            }
            return $"{len:0.##} {sizes[order]}";
        }

        private void btnSelectImage_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Image files (*.jpg, *.jpeg, *.png, *.bmp)|*.jpg;*.jpeg;*.png;*.bmp";
                openFileDialog.Title = "Chọn hình ảnh phim";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        var fileInfo = new FileInfo(openFileDialog.FileName);
                        if (fileInfo.Length > ConfigurationHelper.MaxImageSizeBytes)
                        {
                            ErrorMessageForm.Show($"Kích thước hình ảnh không được vượt quá {FormatFileSize(ConfigurationHelper.MaxImageSizeBytes)}.\nKích thước hiện tại: {FormatFileSize(fileInfo.Length)}", false);
                            return;
                        }

                        selectedImagePath = openFileDialog.FileName;
                        isNewImageSelected = true;

                        if (picImagePreview != null)
                        {
                            using (var image = Image.FromFile(selectedImagePath))
                            {
                                picImagePreview.Image = new Bitmap(image);
                                picImagePreview.Visible = true;
                                lblImageInfo.Visible = false;
                            }
                        }

                        if (sender is Guna.UI2.WinForms.Guna2GradientButton btn)
                        {
                            btn.Text = "✅ Ảnh mới";
                            btn.FillColor = Color.FromArgb(46, 204, 113);
                            btn.FillColor2 = Color.FromArgb(39, 174, 96);
                        }
                    }
                    catch (Exception ex)
                    {
                        ErrorMessageForm.Show($"Lỗi khi tải hình ảnh: {ex.Message}", false);
                    }
                }
            }
        }

        private void btnSelectVideo_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Video files (*.mp4, *.avi, *.mov, *.wmv)|*.mp4;*.avi;*.mov;*.wmv";
                openFileDialog.Title = "Chọn video trailer";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        var fileInfo = new FileInfo(openFileDialog.FileName);
                        if (fileInfo.Length > ConfigurationHelper.MaxVideoSizeBytes)
                        {
                            ErrorMessageForm.Show($"Kích thước video không được vượt quá {FormatFileSize(ConfigurationHelper.MaxVideoSizeBytes)}.\nKích thước hiện tại: {FormatFileSize(fileInfo.Length)}", false);
                            return;
                        }

                        selectedVideoPath = openFileDialog.FileName;
                        isNewVideoSelected = true;

                        lblVideoInfo.Text = $"Video mới: {Path.GetFileName(selectedVideoPath)}";

                        if (sender is Guna.UI2.WinForms.Guna2GradientButton btn)
                        {
                            btn.Text = "✅ Video mới";
                            btn.FillColor = Color.FromArgb(46, 204, 113);
                            btn.FillColor2 = Color.FromArgb(39, 174, 96);
                        }
                    }
                    catch (Exception ex)
                    {
                        ErrorMessageForm.Show($"Lỗi khi tải video: {ex.Message}", false);
                    }
                }
            }
        }

        private void btnAddPrice_Click(object sender, EventArgs e)
        {
            var addPriceForm = new AddPriceForm();
            if (addPriceForm.ShowDialog() == DialogResult.OK)
            {
                moviePrices.Add(addPriceForm.Price);
                RefreshPriceGrid();
            }
        }

        private void btnRemovePrice_Click(object sender, EventArgs e)
        {
            if (dgvPrices.SelectedRows.Count > 0)
            {
                int selectedIndex = dgvPrices.SelectedRows[0].Index;
                if (selectedIndex >= 0 && selectedIndex < moviePrices.Count)
                {
                    moviePrices.RemoveAt(selectedIndex);
                    RefreshPriceGrid();
                }
            }
            else
            {
                ErrorMessageForm.Show("Vui lòng chọn một dòng để xóa.", false);
            }
        }

        private void btnAddAttribute_Click(object sender, EventArgs e)
        {
            var addAttributeForm = new AddAttributeForm();
            if (addAttributeForm.ShowDialog() == DialogResult.OK)
            {
                movieAttributes.Add(addAttributeForm.Attribute);
                RefreshAttributeGrid();
            }
        }

        private void btnRemoveAttribute_Click(object sender, EventArgs e)
        {
            if (dgvAttributes.SelectedRows.Count > 0)
            {
                int selectedIndex = dgvAttributes.SelectedRows[0].Index;
                if (selectedIndex >= 0 && selectedIndex < movieAttributes.Count)
                {
                    movieAttributes.RemoveAt(selectedIndex);
                    RefreshAttributeGrid();
                }
            }
            else
            {
                ErrorMessageForm.Show("Vui lòng chọn một dòng để xóa.", false);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            if (parentForm != null)
            {
                parentForm.ShowMovieList();
            }
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateInput())
                return;

            await UpdateMovie();
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtMovieName.Text))
            {
                ErrorMessageForm.Show("Vui lòng nhập tên phim.", false);
                txtMovieName.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtDuration.Text))
            {
                ErrorMessageForm.Show("Vui lòng nhập thời lượng phim.", false);
                txtDuration.Focus();
                return false;
            }

            if (!int.TryParse(txtDuration.Text, out int duration) || duration <= 0 || duration > 600)
            {
                ErrorMessageForm.Show("Thời lượng phim phải là số nguyên từ 1 đến 600 phút.", false);
                txtDuration.Focus();
                return false;
            }

            if (!string.IsNullOrWhiteSpace(txtRating.Text))
            {
                if (!decimal.TryParse(txtRating.Text, out decimal rating) || rating < 0 || rating > 10)
                {
                    ErrorMessageForm.Show("Đánh giá phải là số thập phân từ 0.0 đến 10.0.", false);
                    txtRating.Focus();
                    return false;
                }
            }

            if (selectedTypeIds.Count == 0)
            {
                ErrorMessageForm.Show("Vui lòng chọn ít nhất một loại phim.", false);
                return false;
            }

            if (moviePrices.Count == 0)
            {
                ErrorMessageForm.Show("Vui lòng thêm ít nhất một mức giá.", false);
                return false;
            }

            return true;
        }

        private async Task UpdateMovie()
        {
            try
            {
                btnSave.Enabled = false;
                btnSave.Text = "Đang cập nhật...";

                string imageUrl = currentMovie.thumbnail_url;
                string imagePublicId = currentMovie.thumbnail_public_id;
                string videoUrl = currentMovie.video_trailer_url;
                string videoPublicId = currentMovie.video_public_id;

                if (isNewImageSelected && !string.IsNullOrEmpty(currentMovie.thumbnail_public_id))
                {
                    await movieService.DeleteImageFromCloudinary(currentMovie.thumbnail_public_id);
                }

                if (isNewImageSelected && !string.IsNullOrWhiteSpace(selectedImagePath))
                {
                    var imageResult = await movieService.UploadImageToCloudinary(selectedImagePath);
                    if (imageResult.success)
                    {
                        imageUrl = imageResult.url;
                        imagePublicId = imageResult.publicId;
                    }
                    else
                    {
                        ErrorMessageForm.Show($"Lỗi khi upload hình ảnh: {imageResult.error}", false);
                        return;
                    }
                }

                if (isNewVideoSelected && !string.IsNullOrEmpty(currentMovie.video_public_id))
                {
                    await movieService.DeleteVideoFromCloudinary(currentMovie.video_public_id);
                }

                if (isNewVideoSelected && !string.IsNullOrWhiteSpace(selectedVideoPath))
                {
                    var videoResult = await movieService.UploadVideoToCloudinary(selectedVideoPath);
                    if (videoResult.success)
                    {
                        videoUrl = videoResult.url;
                        videoPublicId = videoResult.publicId;
                    }
                    else
                    {
                        ErrorMessageForm.Show($"Lỗi khi upload video: {videoResult.error}", false);
                        return;
                    }
                }

                if (selectedTypeIds.Count == 0)
                {
                    ErrorMessageForm.Show("Vui lòng chọn ít nhất một loại phim.", false);
                    return;
                }

                currentMovie.movie_name = txtMovieName.Text.Trim();
                currentMovie.duration = int.Parse(txtDuration.Text);
                currentMovie.thumbnail_url = imageUrl;
                currentMovie.thumbnail_public_id = imagePublicId;
                currentMovie.video_trailer_url = videoUrl;
                currentMovie.video_public_id = videoPublicId;
                currentMovie.rate = string.IsNullOrWhiteSpace(txtRating.Text) ? (decimal?)null : decimal.Parse(txtRating.Text);
                currentMovie.release = dtpReleaseDate.Value.Date;

                bool success = movieService.UpdateMovieWithRelatedData(currentMovie, moviePrices, movieAttributes, selectedTypeIds);

                if (success)
                {
                    ErrorMessageForm.Show("Cập nhật phim thành công!", true);

                    if (parentForm != null)
                    {
                        parentForm.ShowMovieList();
                    }
                }
                else
                {
                    ErrorMessageForm.Show("Có lỗi xảy ra khi cập nhật phim. Vui lòng thử lại.", false);
                }
            }
            catch (Exception ex)
            {
                ErrorMessageForm.Show($"Lỗi khi cập nhật phim: {ex.Message}", false);
            }
            finally
            {
                btnSave.Enabled = true;
                btnSave.Text = "Cập nhật";
            }
        }



        private void btnAddSelectedType_Click(object sender, EventArgs e)
        {
            if (cmbTypes.SelectedIndex > 0)
            {
                var selectedTypeName = cmbTypes.SelectedItem.ToString();
                var selectedType = allTypes.FirstOrDefault(t => t.type_name == selectedTypeName);
                if (selectedType != null && !selectedTypeIds.Contains(selectedType.type_id))
                {
                    selectedTypeIds.Add(selectedType.type_id);
                    RefreshSelectedTypesDisplay();
                    cmbTypes.SelectedIndex = 0;
                }
                else if (selectedType != null)
                {
                    ErrorMessageForm.Show("Loại phim này đã được thêm.", false);
                }
            }
            else
            {
                ErrorMessageForm.Show("Vui lòng chọn loại phim từ danh sách.", false);
            }
        }

        private void btnRemoveType_Click(object sender, EventArgs e)
        {
            if (dgvTypes.SelectedRows.Count > 0)
            {
                var selectedRowIndex = dgvTypes.SelectedRows[0].Index;
                if (selectedRowIndex < selectedTypeIds.Count)
                {
                    selectedTypeIds.RemoveAt(selectedRowIndex);
                    RefreshSelectedTypesDisplay();
                }
            }
            else
            {
                ErrorMessageForm.Show("Vui lòng chọn loại phim cần xóa.", false);
            }
        }
        private void btnAddType_Click(object sender, EventArgs e)
        {
            var typeManagementForm = new Form_Helper.TypeManagementForm();
            if (typeManagementForm.ShowDialog() == DialogResult.OK)
            {
                LoadMovieTypes();
            }
        }

        private void UpdateMovieForm_Load(object sender, EventArgs e)
        {
            guna2VScrollBar2.BindingContainer = panelContent;
            guna2VScrollBar2.AutoScroll = true;

            if (dgvPrices.ScrollBars == ScrollBars.None)
            {
                dgvPrices.ScrollBars = ScrollBars.Vertical;
            }

            if (dgvAttributes.ScrollBars == ScrollBars.None)
            {
                dgvAttributes.ScrollBars = ScrollBars.Vertical;
            }

            if (dgvTypes.ScrollBars == ScrollBars.None)
            {
                dgvTypes.ScrollBars = ScrollBars.Vertical;
            }
        }
    }
}
