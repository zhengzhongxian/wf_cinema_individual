using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using WF_CinemaSummer2025.Services;
using WF_CinemaSummer2025.Repositories;

namespace WF_CinemaSummer2025.UIs.Form_Helper
{
    public partial class AddTypeForm : Form
    {
        private MovieService movieService;
        private type currentType;
        private bool isEditMode;
        public type ResultType { get; private set; }

        public AddTypeForm()
        {
            InitializeComponent();
            movieService = new MovieService();
            isEditMode = false;
            this.Text = "Thêm Loại Phim";
            lblTitle.Text = "🎭 Thêm Loại Phim";
            btnSave.Text = "💾 Thêm";
        }

        public AddTypeForm(type typeToEdit)
        {
            InitializeComponent();
            movieService = new MovieService();
            currentType = typeToEdit;
            isEditMode = true;
            this.Text = "Sửa Loại Phim";
            lblTitle.Text = "✏️ Sửa Loại Phim";
            btnSave.Text = "💾 Cập Nhật";

            // Load data for editing
            txtTypeName.Text = currentType.type_name;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateInput())
                return;

            try
            {
                if (isEditMode)
                {
                    // Update existing type
                    currentType.type_name = txtTypeName.Text.Trim();
                    currentType.updated_at = DateTime.Now;

                    if (movieService.UpdateType(currentType))
                    {
                        ResultType = currentType;
                        ErrorMessageForm.Show("Cập nhật loại phim thành công!", true);
                        this.DialogResult = DialogResult.OK;
                        this.Close();
                    }
                    else
                    {
                        ErrorMessageForm.Show("Có lỗi xảy ra khi cập nhật loại phim.", false);
                    }
                }
                else
                {
                    // Add new type
                    var newType = new type
                    {
                        type_id = Guid.NewGuid(),
                        type_name = txtTypeName.Text.Trim(),
                        created_at = DateTime.Now,
                        updated_at = DateTime.Now
                    };

                    if (movieService.AddType(newType))
                    {
                        ResultType = newType;
                        ErrorMessageForm.Show("Thêm loại phim thành công!", true);
                        this.DialogResult = DialogResult.OK;
                        this.Close();
                    }
                    else
                    {
                        ErrorMessageForm.Show("Có lỗi xảy ra khi thêm loại phim.", false);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorMessageForm.Show($"Lỗi: {ex.Message}", false);
            }
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtTypeName.Text))
            {
                ErrorMessageForm.Show("Vui lòng nhập tên loại phim.", false);
                txtTypeName.Focus();
                return false;
            }

            if (txtTypeName.Text.Trim().Length < 2)
            {
                ErrorMessageForm.Show("Tên loại phim phải có ít nhất 2 ký tự.", false);
                txtTypeName.Focus();
                return false;
            }

            if (txtTypeName.Text.Trim().Length > 100)
            {
                ErrorMessageForm.Show("Tên loại phim không được vượt quá 100 ký tự.", false);
                txtTypeName.Focus();
                return false;
            }

            // Check if type name already exists (except for current type in edit mode)
            try
            {
                var existingTypes = movieService.GetAllTypes();
                foreach (var type in existingTypes)
                {
                    if (type.type_name.Trim().Equals(txtTypeName.Text.Trim(), StringComparison.OrdinalIgnoreCase))
                    {
                        if (!isEditMode || type.type_id != currentType.type_id)
                        {
                            ErrorMessageForm.Show("Tên loại phim này đã tồn tại.", false);
                            txtTypeName.Focus();
                            return false;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorMessageForm.Show($"Lỗi khi kiểm tra tên loại phim: {ex.Message}", false);
                return false;
            }

            return true;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
