using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using WF_CinemaSummer2025.Services;
using WF_CinemaSummer2025.Repositories;

namespace WF_CinemaSummer2025.UIs.Form_Helper
{
    public partial class TypeManagementForm : Form
    {
        private MovieService movieService;
        private List<type> allTypes;

        public TypeManagementForm()
        {
            InitializeComponent();
            movieService = new MovieService();
            LoadTypes();
        }

        private void LoadTypes()
        {
            try
            {
                allTypes = movieService.GetAllTypes();
                RefreshTypeList();
            }
            catch (Exception ex)
            {
                ErrorMessageForm.Show($"Lỗi khi tải danh sách loại phim: {ex.Message}", false);
            }
        }

        private void RefreshTypeList()
        {
            lstTypes.Items.Clear();
            foreach (var type in allTypes)
            {
                var item = new ListViewItem(type.type_name);
                item.Tag = type;
                item.SubItems.Add(type.created_at?.ToString("dd/MM/yyyy HH:mm") ?? "");
                lstTypes.Items.Add(item);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            var addForm = new AddTypeForm();
            if (addForm.ShowDialog() == DialogResult.OK)
            {
                LoadTypes();
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (lstTypes.SelectedItems.Count == 0)
            {
                ErrorMessageForm.Show("Vui lòng chọn một loại phim để sửa.", false);
                return;
            }

            var selectedType = (type)lstTypes.SelectedItems[0].Tag;
            var editForm = new AddTypeForm(selectedType);
            if (editForm.ShowDialog() == DialogResult.OK)
            {
                LoadTypes();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (lstTypes.SelectedItems.Count == 0)
            {
                ErrorMessageForm.Show("Vui lòng chọn một loại phim để xóa.", false);
                return;
            }

            var selectedType = (type)lstTypes.SelectedItems[0].Tag;
            
            var result = MessageBox.Show($"Bạn có chắc chắn muốn xóa loại phim '{selectedType.type_name}'?", 
                "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            
            if (result == DialogResult.Yes)
            {
                try
                {
                    // Check if type is being used by any movie
                    if (IsTypeInUse(selectedType.type_id))
                    {
                        ErrorMessageForm.Show("Không thể xóa loại phim này vì đang được sử dụng bởi một số phim.", false);
                        return;
                    }

                    if (movieService.DeleteType(selectedType.type_id))
                    {
                        ErrorMessageForm.Show("Xóa loại phim thành công!", true);
                        LoadTypes();
                    }
                    else
                    {
                        ErrorMessageForm.Show("Có lỗi xảy ra khi xóa loại phim.", false);
                    }
                }
                catch (Exception ex)
                {
                    ErrorMessageForm.Show($"Lỗi khi xóa loại phim: {ex.Message}", false);
                }
            }
        }

        private bool IsTypeInUse(Guid typeId)
        {
            try
            {
                return movieService.IsTypeInUse(typeId);
            }
            catch
            {
                return true; // Assume it's in use if we can't check
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void lstTypes_DoubleClick(object sender, EventArgs e)
        {
            btnEdit_Click(sender, e);
        }
    }
}
