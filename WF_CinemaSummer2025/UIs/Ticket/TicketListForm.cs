﻿using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using WF_CinemaSummer2025.Repositories;
using WF_CinemaSummer2025.Services;
using WF_CinemaSummer2025.UIs.Form_Helper;

namespace WF_CinemaSummer2025.UIs.Ticket
{
    public partial class TicketListForm : Form
    {
        private TicketService ticketService;
        private schedule currentSchedule;
        private user currentUser;

        public TicketListForm(schedule schedule, user user)
        {
            InitializeComponent();
            ticketService = new TicketService();
            currentSchedule = schedule;
            currentUser = user;

            InitializeForm();
            LoadTicketData();
        }

        private void InitializeForm()
        {

            var movieName = currentSchedule.movy?.movie_name ?? "N/A";
            var roomName = currentSchedule.room?.room_name ?? "N/A";
            var showTime = currentSchedule.show_time.ToString("dd/MM/yyyy HH:mm");

            lblTitle.Text = $"🎫 Danh Sách Vé - {movieName}";
            this.Text = $"Danh Sách Vé - {movieName} - {roomName} - {showTime}";

            SetupDataGridView();
        }

        private void SetupDataGridView()
        {
            dgvTickets.AutoGenerateColumns = false;
            dgvTickets.Columns.Clear();

            var ticketIdColumn = new DataGridViewTextBoxColumn
            {
                Name = "TicketId",
                HeaderText = "🎫 Mã Vé",
                Width = 140,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Font = new Font("Be Vietnam Pro", 11F, FontStyle.Bold),
                    ForeColor = Color.FromArgb(52, 152, 219),
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                }
            };
            dgvTickets.Columns.Add(ticketIdColumn);

            var seatColumn = new DataGridViewTextBoxColumn
            {
                Name = "SeatLabel",
                HeaderText = "💺 Ghế",
                Width = 80,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                    ForeColor = Color.FromArgb(155, 89, 182),
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                }
            };
            dgvTickets.Columns.Add(seatColumn);

            var customerColumn = new DataGridViewTextBoxColumn
            {
                Name = "Customer",
                HeaderText = "👤 Khách Hàng",
                Width = 150,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Font = new Font("Segoe UI", 10F),
                    ForeColor = Color.White,
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                }
            };
            dgvTickets.Columns.Add(customerColumn);

            var ticketTypeColumn = new DataGridViewTextBoxColumn
            {
                Name = "TicketType",
                HeaderText = "🏷️ Loại Vé",
                Width = 100,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Font = new Font("Be Vietnam Pro", 10F),
                    ForeColor = Color.FromArgb(241, 196, 15),
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                }
            };
            dgvTickets.Columns.Add(ticketTypeColumn);

            var priceColumn = new DataGridViewTextBoxColumn
            {
                Name = "Price",
                HeaderText = "💰 Giá",
                Width = 100,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Format = "N0",
                    Font = new Font("Be Vietnam Pro", 11F, FontStyle.Bold),
                    ForeColor = Color.FromArgb(46, 204, 113),
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                }
            };
            dgvTickets.Columns.Add(priceColumn);

            var paymentColumn = new DataGridViewTextBoxColumn
            {
                Name = "Payment",
                HeaderText = "💳 Thanh Toán",
                Width = 120,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Font = new Font("Be Vietnam Pro", 10F),
                    ForeColor = Color.FromArgb(230, 126, 34),
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                }
            };
            dgvTickets.Columns.Add(paymentColumn);

            var statusColumn = new DataGridViewTextBoxColumn
            {
                Name = "Status",
                HeaderText = "📊 Trạng Thái",
                Width = 120,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Font = new Font("Be Vietnam Pro", 11F, FontStyle.Bold),
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                }
            };
            dgvTickets.Columns.Add(statusColumn);

            var createdAtColumn = new DataGridViewTextBoxColumn
            {
                Name = "CreatedAt",
                HeaderText = "📅 Ngày Tạo",
                Width = 140,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Format = "dd/MM/yyyy HH:mm",
                    Font = new Font("Be Vietnam Pro", 9F),
                    ForeColor = Color.FromArgb(149, 165, 166),
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                }
            };
            dgvTickets.Columns.Add(createdAtColumn);

            dgvTickets.CellFormatting += DgvTickets_CellFormatting;
            dgvTickets.CellMouseEnter += DgvTickets_CellMouseEnter;
            dgvTickets.CellMouseLeave += DgvTickets_CellMouseLeave;
            dgvTickets.CellMouseClick += DgvTickets_CellMouseClick; // Thêm event cho chuột phải
        }

        private void DgvTickets_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvTickets.Columns[e.ColumnIndex].Name == "Status")
            {
                var row = dgvTickets.Rows[e.RowIndex];
                var ticket = row.Tag as ticket;

                if (ticket != null)
                {
                    if (ticket.ispaid == true)
                    {

                        e.CellStyle.BackColor = Color.FromArgb(193, 17, 25);
                        e.CellStyle.ForeColor = Color.White;
                        e.Value = "✅ Đã thanh toán";
                    }
                    else
                    {

                        e.CellStyle.BackColor = Color.FromArgb(108, 117, 125);
                        e.CellStyle.ForeColor = Color.White;
                        e.Value = "⏳ Chưa thanh toán";
                    }

                    e.CellStyle.Font = new Font("Be Vietnam Pro", 11F, FontStyle.Bold);
                    e.CellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                }
            }
        }

        private void DgvTickets_CellMouseEnter(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                dgvTickets.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.FromArgb(52, 73, 94);
            }
        }

        private void DgvTickets_CellMouseLeave(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {

                if (e.RowIndex % 2 == 0)
                {
                    dgvTickets.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.FromArgb(33, 42, 57);
                }
                else
                {
                    dgvTickets.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.FromArgb(44, 48, 52);
                }
            }
        }

        private void LoadTicketData()
        {
            try
            {
                var tickets = ticketService.GetTicketsBySchedule(currentSchedule.schedule_id);
                dgvTickets.Rows.Clear();

                foreach (var ticket in tickets)
                {
                    var row = new DataGridViewRow();
                    row.CreateCells(dgvTickets);

                    row.Cells[0].Value = ticket.ticket_id;
                    var convertedSeatLabel = ConvertSeatLabelForDisplay(ticket.seat_label);
                    System.Diagnostics.Debug.WriteLine($"Original: {ticket.seat_label} -> Converted: {convertedSeatLabel}");
                    row.Cells[1].Value = convertedSeatLabel;
                    row.Cells[2].Value = ticket.customer?.fullname ?? "N/A";
                    row.Cells[3].Value = GetTicketTypeName(ticket.ticket_type_id);
                    row.Cells[4].Value = $"{ticket.price:N0} VNĐ";
                    row.Cells[5].Value = GetPaymentMethodName(ticket.payment);

                    row.Cells[6].Value = "";
                    row.Cells[7].Value = ticket.created_at?.ToString("dd/MM/yyyy HH:mm") ?? "N/A";

                    row.Tag = ticket;
                    dgvTickets.Rows.Add(row);
                }

                // Force refresh the DataGridView
                dgvTickets.Refresh();
                dgvTickets.Invalidate();
            }
            catch (Exception ex)
            {
                ErrorMessageForm.Show($"Lỗi khi tải danh sách vé: {ex.Message}", false);
            }
        }

        private string GetTicketTypeName(int ticketTypeId)
        {
            switch (ticketTypeId)
            {
                case 0: return "Trẻ em";
                case 1: return "Học sinh";
                case 2: return "Người lớn";
                default: return "N/A";
            }
        }

        private string GetPaymentMethodName(int paymentMethod)
        {
            switch (paymentMethod)
            {
                case 0: return "Tiền mặt";
                case 1: return "PayOS";
                default: return "N/A";
            }
        }

        private string ConvertSeatLabelForDisplay(string seatLabel)
        {
            try
            {
                // Get the seat layout for this room to find the correct mapping
                var seatInfos = ticketService.GenerateSeatLayoutBySections(currentSchedule.room_id);

                // Find the seat info that matches this seat_label
                var matchingSeat = seatInfos.FirstOrDefault(s => s.SeatLabel == seatLabel);

                if (matchingSeat != null)
                {
                    // Return the section-based format (like A1, B49, C30)
                    var result = $"{matchingSeat.SectionName}{matchingSeat.SeatNumber}";
                    System.Diagnostics.Debug.WriteLine($"Seat mapping: {seatLabel} -> {result} (Section: {matchingSeat.SectionName}, SeatNumber: {matchingSeat.SeatNumber})");
                    return result;
                }

                // Fallback: if not found in seat layout, return original
                System.Diagnostics.Debug.WriteLine($"No mapping found for: {seatLabel}, returning original");
                return seatLabel;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error in ConvertSeatLabelForDisplay: {ex.Message}");
                return seatLabel;
            }
        }

        private void DgvTickets_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right && e.RowIndex >= 0)
            {
                // Select the row
                dgvTickets.ClearSelection();
                dgvTickets.Rows[e.RowIndex].Selected = true;

                // Get the ticket from the selected row
                var ticket = dgvTickets.Rows[e.RowIndex].Tag as ticket;
                if (ticket != null)
                {
                    // Create and show context menu tại vị trí chuột
                    var contextMenu = CreateTicketContextMenu(ticket);

                    // Lấy vị trí chuột hiện tại trên màn hình
                    Point mousePosition = Control.MousePosition;
                    contextMenu.Show(mousePosition);
                }
            }
        }

        private ContextMenuStrip CreateTicketContextMenu(ticket ticket)
        {
            var contextMenu = new ContextMenuStrip();
            contextMenu.Font = new Font("Be Vietnam Pro", 10F);

            // Chỉ hiển thị menu in vé nếu vé đã thanh toán
            if (ticket.ispaid == true)
            {
                var printTicketItem = new ToolStripMenuItem("🖨️ In vé");
                printTicketItem.Click += (sender, e) => PrintTicket(ticket);
                contextMenu.Items.Add(printTicketItem);
            }
            else
            {
                var noPrintItem = new ToolStripMenuItem("❌ Chưa thể in vé (chưa thanh toán)");
                noPrintItem.Enabled = false;
                noPrintItem.ForeColor = Color.Gray;
                contextMenu.Items.Add(noPrintItem);
            }

            return contextMenu;
        }

        private void PrintTicket(ticket ticket)
        {
            try
            {
                // Kiểm tra null trước khi xử lý
                if (ticket == null)
                {
                    MessageBox.Show("Không thể in vé: Thông tin vé không hợp lệ.", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (!ValidateDataForPrinting())
                {
                    MessageBox.Show("Không thể in vé: Thông tin lịch chiếu không đầy đủ.", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Tạo nội dung vé để in
                var ticketContent = GenerateTicketContent(ticket);

                if (string.IsNullOrEmpty(ticketContent))
                {
                    MessageBox.Show("Không thể tạo nội dung vé.", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Hiển thị preview trước khi xuất PDF
                TicketPrintPreviewForm printPreviewForm = null;
                try
                {
                    printPreviewForm = new TicketPrintPreviewForm(ticketContent, ticket.ticket_id);
                    var result = printPreviewForm.ShowDialog();

                    // Log kết quả
                    System.Diagnostics.Debug.WriteLine($"Print preview form closed with result: {result}");
                }
                catch (ArgumentException argEx)
                {
                    MessageBox.Show($"Dữ liệu vé không hợp lệ: {argEx.Message}", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                finally
                {
                    printPreviewForm?.Dispose();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi xuất vé: {ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                System.Diagnostics.Debug.WriteLine($"Print ticket error: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"Stack trace: {ex.StackTrace}");
            }
        }

        private string GenerateTicketContent(ticket ticket)
        {
            try
            {
                // Kiểm tra null references
                if (ticket == null)
                {
                    System.Diagnostics.Debug.WriteLine("Ticket is null in GenerateTicketContent");
                    return null;
                }

                if (currentSchedule == null)
                {
                    System.Diagnostics.Debug.WriteLine("CurrentSchedule is null in GenerateTicketContent");
                    return null;
                }

                var movieName = currentSchedule.movy?.movie_name ?? "N/A";
                var roomName = currentSchedule.room?.room_name ?? "N/A";
                var showTime = currentSchedule.show_time.ToString("dd/MM/yyyy HH:mm");
                var seatLabel = ConvertSeatLabelForDisplay(ticket.seat_label ?? "N/A");
                var customerName = ticket.customer?.fullname ?? "N/A";
                var ticketType = GetTicketTypeName(ticket.ticket_type_id);
                var price = $"{ticket.price:N0} VNĐ";
                var paymentMethod = GetPaymentMethodName(ticket.payment);
                var createdAt = ticket.created_at?.ToString("dd/MM/yyyy HH:mm") ?? "N/A";

                return $@"
╔══════════════════════════════════════════════════════════════╗
║                        🎬 VÉ XEM PHIM 🎬                        ║
║                      HOMUE CINEMA SUMMER 2025                   ║
╠══════════════════════════════════════════════════════════════╣
║                                                              ║
║  🎫 Mã vé: {ticket.ticket_id,-45} ║
║  🎭 Phim: {movieName,-46} ║
║  🏛️ Phòng: {roomName,-45} ║
║  💺 Ghế: {seatLabel,-47} ║
║  ⏰ Suất chiếu: {showTime,-39} ║
║                                                              ║
║  👤 Khách hàng: {customerName,-41} ║
║  🏷️ Loại vé: {ticketType,-43} ║
║  💰 Giá vé: {price,-45} ║
║  💳 Thanh toán: {paymentMethod,-41} ║
║  📅 Ngày mua: {createdAt,-42} ║
║                                                              ║
╠══════════════════════════════════════════════════════════════╣
║                    🎉 CHÚC BẠN XEM PHIM VUI VẺ! 🎉              ║
║                 Vui lòng có mặt trước giờ chiếu 15 phút        ║
╚══════════════════════════════════════════════════════════════╝
";
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error generating ticket content: {ex.Message}");
                return null;
            }
        }

        private void btnAddTicket_Click(object sender, EventArgs e)
        {
            // Kiểm tra trạng thái lịch chiếu trước khi cho phép thêm vé
            if (IsScheduleShowingOrPassed())
            {
                MessageBox.Show("Không thể thêm vé cho lịch chiếu đã bắt đầu hoặc đã kết thúc!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var addTicketForm = new AddTicketForm(currentSchedule, currentUser);
            if (addTicketForm.ShowDialog() == DialogResult.OK)
            {
                LoadTicketData();
            }
        }

        private bool IsScheduleShowingOrPassed()
        {
            var now = DateTime.Now;
            var showTime = currentSchedule.show_time;

            // Giả sử mỗi phim chiếu khoảng 2 tiếng
            var estimatedEndTime = showTime.AddHours(2);

            // Nếu hiện tại >= thời gian bắt đầu chiếu thì không cho thêm vé
            return now >= showTime;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {

            var mainForm = FindMainForm();
            if (mainForm != null)
            {
                mainForm.ShowScheduleList();
            }
            else
            {
                this.Close();
            }
        }

        private MainForm FindMainForm()
        {

            Control parent = this.Parent;
            while (parent != null && !(parent is MainForm))
            {
                parent = parent.Parent;
            }
            return parent as MainForm;
        }

        private bool ValidateDataForPrinting()
        {
            if (currentSchedule == null)
            {
                System.Diagnostics.Debug.WriteLine("CurrentSchedule is null - cannot print ticket");
                return false;
            }

            if (currentSchedule.movy == null)
            {
                System.Diagnostics.Debug.WriteLine("Movie information is null - cannot print ticket");
                return false;
            }

            if (currentSchedule.room == null)
            {
                System.Diagnostics.Debug.WriteLine("Room information is null - cannot print ticket");
                return false;
            }

            return true;
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            try
            {
                // Cleanup resources
                ticketService = null;
                currentSchedule = null;
                currentUser = null;
                System.Diagnostics.Debug.WriteLine("TicketListForm closed and resources cleaned up");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error during TicketListForm cleanup: {ex.Message}");
            }
            finally
            {
                base.OnFormClosed(e);
            }
        }

        private void TicketListForm_Load(object sender, EventArgs e)
        {
            guna2VScrollBar1.BindingContainer = dgvTickets;
            guna2VScrollBar1.AutoScroll = true;
            if (dgvTickets.ScrollBars == ScrollBars.None)
            {
                dgvTickets.ScrollBars = ScrollBars.Vertical;
            }
        }
    }
}

