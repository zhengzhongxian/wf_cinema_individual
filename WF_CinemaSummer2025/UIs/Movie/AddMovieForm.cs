using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WF_CinemaSummer2025.Repositories;
using WF_CinemaSummer2025.Services;
using WF_CinemaSummer2025.UIs.Form_Helper;
using WF_CinemaSummer2025.Helpers;

namespace WF_CinemaSummer2025.UIs.Movie
{
    public partial class AddMovieForm : Form
    {
        private MovieService movieService;

        private List<price> moviePrices;
        private List<movie_attributes> movieAttributes;
        private List<type> allTypes;
        private List<Guid> selectedTypeIds;
        private MainForm parentForm;

        private string selectedImagePath = "";
        private string selectedVideoPath = "";

        public AddMovieForm(MainForm parent)
        {
            InitializeComponent();
            parentForm = parent;
            movieService = new MovieService();
            moviePrices = new List<price>();
            movieAttributes = new List<movie_attributes>();
            selectedTypeIds = new List<Guid>();

// Remove Cloudinary initialization - will use MovieService instead
            this.WindowState = FormWindowState.Maximized;
            InitializeForm();
        }

        private void InitializeForm()
        {

            this.WindowState = FormWindowState.Maximized;
            this.FormBorderStyle = FormBorderStyle.None;

            InitializePriceDataGrid();
            InitializeAttributeDataGrid();

            InitializeImageUpload();

            LoadMovieTypes();

            dtpReleaseDate.Value = DateTime.Now.Date;
            dtpReleaseDate.Enabled = true;
            dtpReleaseDate.Visible = true;

            txtDuration.KeyPress += TxtDuration_KeyPress;
            txtRating.KeyPress += TxtRating_KeyPress;

            txtDuration.PlaceholderText = "Nhập số phút (1-600)";
            txtRating.PlaceholderText = "Nhập điểm (0.0-10.0)";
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
                Width = 360,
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

            if (panelImagePreview != null && picImagePreview != null)
            {
                picImagePreview.SizeMode = PictureBoxSizeMode.Zoom;
                picImagePreview.BackColor = Color.FromArgb(248, 249, 250);

                var lblPlaceholder = new Label
                {
                    Text = "Chưa chọn hình ảnh\nClick 'Chọn Hình Ảnh' để upload",
                    TextAlign = ContentAlignment.MiddleCenter,
                    Dock = DockStyle.Fill,
                    ForeColor = Color.Gray,
                    Font = new Font("Be Vietnam Pro", 10)
                };
                panelImagePreview.Controls.Add(lblPlaceholder);
                lblPlaceholder.BringToFront();
            }
        }

        private void btnSelectImage_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Image files (*.jpg, *.jpeg, *.png, *.gif)|*.jpg;*.jpeg;*.png;*.gif";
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

                    if (picImagePreview != null)
                        {

                            panelImagePreview.Controls.Clear();
                            panelImagePreview.Controls.Add(picImagePreview);

                            using (var image = Image.FromFile(selectedImagePath))
                            {
                                picImagePreview.Image = new Bitmap(image);
                            }
                        }

                    if (sender is Guna.UI2.WinForms.Guna2GradientButton btn)
                        {
                            btn.Text = "✅ Đã chọn hình ảnh";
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

                        if (lblVideoInfo != null && webVideoPreview != null)
                        {

                            lblVideoInfo.Visible = false;
                            webVideoPreview.Visible = true;

                            string videoHtml = $@"
                            <html>
                            <body style='margin:0; padding:0; background-color:#f8f9fa;'>
                                <video width='100%' height='100%' controls style='object-fit:contain;'>
                                    <source src='file:
                                    <p style='text-align:center; padding:20px; color:#666;'>
                                        🎬 Video: {fileInfo.Name}<br>
                                        📊 Size: {fileInfo.Length / (1024 * 1024):F1} MB<br>
                                        ⚠️ Browser không hỗ trợ video preview
                                    </p>
                                </video>
                            </body>
                            </html>";

                            webVideoPreview.DocumentText = videoHtml;
                        }

                        if (sender is Guna.UI2.WinForms.Guna2GradientButton btn)
                        {
                            btn.Text = "✅ Đã chọn video";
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
                ErrorMessageForm.Show($"Lỗi khi tải loại phim: {ex.Message}", false);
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
            dgvAttributes.DataSource = movieAttributes.ToList();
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

        private void btnBack_Click(object sender, EventArgs e)
        {
            if (parentForm != null)
            {
                parentForm.ShowMovieList();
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
                ErrorMessageForm.Show("Vui lòng chọn giá vé cần xóa.", false);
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
                ErrorMessageForm.Show("Vui lòng chọn thuộc tính cần xóa.", false);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            if (parentForm != null)
            {
                parentForm.ShowMovieList();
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

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (ValidateInput())
            {
                SaveMovie();
            }
        }

        private bool ValidateInput()
        {

            if (string.IsNullOrWhiteSpace(txtMovieName.Text))
            {
                ErrorMessageForm.Show("Vui lòng nhập tên phim.", false);
                txtMovieName.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtDuration.Text) || !int.TryParse(txtDuration.Text, out int duration) || duration <= 0 || duration > 600)
            {
                ErrorMessageForm.Show("Vui lòng nhập thời lượng phim hợp lệ (1-600 phút).", false);
                txtDuration.Focus();
                return false;
            }

            if (!string.IsNullOrWhiteSpace(txtRating.Text))
            {
                if (!decimal.TryParse(txtRating.Text, out decimal rating) || rating < 0 || rating > 10)
                {
                    ErrorMessageForm.Show("Đánh giá phải là số từ 0.0 đến 10.0.", false);
                    txtRating.Focus();
                    return false;
                }
            }

            if (string.IsNullOrWhiteSpace(selectedImagePath))
            {
                ErrorMessageForm.Show("Vui lòng chọn hình ảnh phim.", false);
                return false;
            }

            return true;
        }

        private async void SaveMovie()
        {
            try
            {

                btnSave.Enabled = false;
                btnSave.Text = "Đang lưu...";

                string imageUrl = "";
                string imagePublicId = "";
                if (!string.IsNullOrWhiteSpace(selectedImagePath))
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

                string videoUrl = "";
                string videoPublicId = "";
                if (!string.IsNullOrWhiteSpace(selectedVideoPath))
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

                var movie = new movy
                {
                    movie_name = txtMovieName.Text.Trim(),
                    duration = int.Parse(txtDuration.Text),
                    thumbnail_url = imageUrl,
                    thumbnail_public_id = imagePublicId,
                    video_trailer_url = videoUrl,
                    video_public_id = videoPublicId,
                    rate = string.IsNullOrWhiteSpace(txtRating.Text) ? (decimal?)null : decimal.Parse(txtRating.Text),
                    release = dtpReleaseDate.Value.Date
                };

                bool success = movieService.AddMovieWithRelatedData(movie, moviePrices, movieAttributes, selectedTypeIds);

                if (success)
                {
                    ErrorMessageForm.Show("Thêm phim thành công!", true);

                if (parentForm != null)
                    {
                        parentForm.ShowMovieList();
                    }
                }
                else
                {
                    ErrorMessageForm.Show("Có lỗi xảy ra khi thêm phim. Vui lòng thử lại.", false);
                }
            }
            catch (Exception ex)
            {
                ErrorMessageForm.Show($"Lỗi khi lưu phim: {ex.Message}", false);
            }
            finally
            {

                btnSave.Enabled = true;
                btnSave.Text = "💾 Lưu Phim";
            }
        }



        private string FormatFileSize(long bytes)
        {
            if (bytes >= 1024 * 1024 * 1024)
            {
                return $"{bytes / (1024.0 * 1024.0 * 1024.0):F1} GB";
            }
            else if (bytes >= 1024 * 1024)
            {
                return $"{bytes / (1024.0 * 1024.0):F1} MB";
            }
            else if (bytes >= 1024)
            {
                return $"{bytes / 1024.0:F1} KB";
            }
            else
            {
                return $"{bytes} bytes";
            }
        }

        private void TxtDuration_KeyPress(object sender, KeyPressEventArgs e)
        {

            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void TxtRating_KeyPress(object sender, KeyPressEventArgs e)
        {

            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar) && e.KeyChar != '.')
            {
                e.Handled = true;
            }

            if (e.KeyChar == '.' && (sender as Guna.UI2.WinForms.Guna2TextBox).Text.Contains("."))
            {
                e.Handled = true;
            }
        }

        private void ApplyModernDataGridViewStyle(DataGridView dgv)
        {

            dgv.AutoGenerateColumns = false;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.ReadOnly = true;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;

            dgv.BackgroundColor = Color.FromArgb(33, 42, 57);
            dgv.BorderStyle = BorderStyle.None;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.GridColor = Color.FromArgb(50, 56, 62);

            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(114, 117, 119);
            dgv.DefaultCellStyle.SelectionForeColor = Color.White;

            dgv.RowHeadersVisible = false;
            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(15, 16, 18);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Be Vietnam Pro", 11F, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv.ColumnHeadersDefaultCellStyle.Padding = new Padding(5, 6, 5, 6);
            dgv.ColumnHeadersHeight = 55;

            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(44, 48, 52);
            dgv.DefaultCellStyle.BackColor = Color.FromArgb(33, 42, 57);
            dgv.DefaultCellStyle.Font = new Font("Be Vietnam Pro", 10F);
            dgv.DefaultCellStyle.ForeColor = Color.White;
            dgv.RowTemplate.Height = 55;

            dgv.CellMouseEnter += (sender, e) => {
                if (e.RowIndex >= 0)
                {
                    dgv.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.FromArgb(52, 73, 94);
                }
            };

            dgv.CellMouseLeave += (sender, e) => {
                if (e.RowIndex >= 0)
                {

                    if (e.RowIndex % 2 == 0)
                        dgv.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.FromArgb(33, 42, 57);
                    else
                        dgv.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.FromArgb(44, 48, 52);
                }
            };

}

        private void AddMovieForm_Load(object sender, EventArgs e)
        {
            guna2VScrollBar2.BindingContainer = panelContent;
            guna2VScrollBar2.AutoScroll = true;
        }
    }
}
