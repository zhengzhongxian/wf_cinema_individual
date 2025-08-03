using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using WF_CinemaSummer2025.OModels;
using WF_CinemaSummer2025.Repositories;
using WF_CinemaSummer2025.Services;
using WF_CinemaSummer2025.UIs.Form_Helper;

namespace WF_CinemaSummer2025.UIs.Ticket
{
    public partial class AddTicketForm : Form
    {
        private TicketService ticketService;
        private FoodService foodService;
        private schedule currentSchedule;
        private user currentUser;
        private List<string> occupiedSeats;
        private List<room_sections> roomSections;
        private Dictionary<string, int> selectedSeats = new Dictionary<string, int>();
        private Dictionary<string, decimal> seatPrices = new Dictionary<string, decimal>();
        private List<string> ticketTypes = new List<string>();

        private List<WF_CinemaSummer2025.OModels.FoodOrderItem> selectedFoodItems;
        private decimal foodTotalAmount = 0;

        public AddTicketForm(schedule schedule, user user)
        {
            InitializeComponent();
            ticketService = new TicketService();
            foodService = new FoodService();
            currentSchedule = schedule;
            currentUser = user;
            selectedFoodItems = new List<WF_CinemaSummer2025.OModels.FoodOrderItem>();

            InitializeForm();
            LoadSeatLayout();
        }

        private void InitializeForm()
        {
            var movieName = currentSchedule.movy?.movie_name ?? "N/A";
            lblTitle.Text = $"🎬 Thêm Vé - {movieName}";
            this.Text = $"Thêm Vé - {movieName}";
            ticketTypes = ticketService.GetTicketTypes();

            cmbPaymentMethod.Items.Clear();
            var paymentMethods = ticketService.GetPaymentMethods();
            foreach (var method in paymentMethods)
            {
                cmbPaymentMethod.Items.Add(method);
            }
            cmbPaymentMethod.SelectedIndex = 0;
            occupiedSeats = ticketService.GetOccupiedSeatLabels(currentSchedule.schedule_id);
            roomSections = ticketService.GetRoomSections(currentSchedule.room_id);
        }

        private void btnSelectTicketTypes_Click(object sender, EventArgs e)
        {
            ShowTicketTypeSelection();
        }


        private void ShowTicketTypeSelection()
        {
            lblTicketInfo.Visible = false;
            lblSelectedSeat.Visible = false;
            lblPaymentMethod.Visible = false;
            cmbPaymentMethod.Visible = false;
            btnSelectTicketTypes.Visible = false;
            btnSelectFood.Visible = false;
            lblFoodTotal.Visible = false;
            lblTotalPrice.Visible = false;
            btnPayment.Visible = false;
            panelTicketTypeSelection.Visible = true;
            panelTicketTypeSelection.BringToFront();
            LoadTicketTypeSelection();
        }

        private void ShowTicketInfo()
        {
            panelTicketTypeSelection.Visible = false;
            lblTicketInfo.Visible = true;
            lblSelectedSeat.Visible = true;
            lblPaymentMethod.Visible = true;
            cmbPaymentMethod.Visible = true;
            btnSelectTicketTypes.Visible = true;
            btnSelectFood.Visible = true;
            lblFoodTotal.Visible = true;
            lblTotalPrice.Visible = true;
            btnPayment.Visible = true;
            UpdateTotalPriceDisplay();
        }

        private void LoadSeatLayout()
        {
            flpSeats.Controls.Clear();

            CreateSeatLegend();

            var seatInfos = ticketService.GenerateSeatLayoutBySections(currentSchedule.room_id);

            if (seatInfos.Any())
            {
                CreateNumberedSeatLayout(seatInfos);
            }
        }

        private void CreateSeatLegend()
        {
            var legendPanel = new Panel
            {
                Size = new Size(flpSeats.Width - 40, 100),
                BackColor = Color.FromArgb(25, 25, 25),
                Margin = new Padding(0, 0, 0, 15)
            };

            var legendTitle = new Label
            {
                Text = "📝 Chú thích:",
                Font = new Font("Be Vietnam Pro", 10, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(10, 10),
                Size = new Size(100, 25),
                BackColor = Color.Transparent
            };
            legendPanel.Controls.Add(legendTitle);

            var availableBtn = new Button
            {
                Text = "21",
                Size = new Size(45, 35),
                Location = new Point(10, 40),
                Font = new Font("Be Vietnam Pro", 9, FontStyle.Bold),
                BackColor = Color.FromArgb(52, 152, 219),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Enabled = false
            };
            availableBtn.FlatAppearance.BorderSize = 1;
            availableBtn.FlatAppearance.BorderColor = Color.FromArgb(60, 60, 60);
            legendPanel.Controls.Add(availableBtn);

            var availableLabel = new Label
            {
                Text = "Ghế thường",
                Font = new Font("Be Vietnam Pro", 9),
                ForeColor = Color.White,
                Location = new Point(10, 78),
                Size = new Size(70, 20),
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleCenter
            };
            legendPanel.Controls.Add(availableLabel);

            var vipBtn = new Button
            {
                Text = "1",
                Size = new Size(45, 35),
                Location = new Point(90, 40),
                Font = new Font("Be Vietnam Pro", 9, FontStyle.Bold),
                BackColor = Color.FromArgb(241, 196, 15),
                ForeColor = Color.Black,
                FlatStyle = FlatStyle.Flat,
                Enabled = false
            };
            vipBtn.FlatAppearance.BorderSize = 1;
            vipBtn.FlatAppearance.BorderColor = Color.FromArgb(60, 60, 60);
            legendPanel.Controls.Add(vipBtn);

            var vipLabel = new Label
            {
                Text = "Ghế VIP",
                Font = new Font("Be Vietnam Pro", 9),
                ForeColor = Color.White,
                Location = new Point(90, 78),
                Size = new Size(60, 20),
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleCenter
            };
            legendPanel.Controls.Add(vipLabel);

            var occupiedBtn = new Button
            {
                Text = "31",
                Size = new Size(45, 35),
                Location = new Point(170, 40),
                Font = new Font("Be Vietnam Pro", 9, FontStyle.Bold),
                BackColor = Color.FromArgb(149, 165, 166),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Enabled = false
            };
            occupiedBtn.FlatAppearance.BorderSize = 1;
            occupiedBtn.FlatAppearance.BorderColor = Color.FromArgb(60, 60, 60);
            legendPanel.Controls.Add(occupiedBtn);

            var occupiedLabel = new Label
            {
                Text = "Đã đặt",
                Font = new Font("Be Vietnam Pro", 9),
                ForeColor = Color.White,
                Location = new Point(170, 78),
                Size = new Size(50, 20),
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleCenter
            };
            legendPanel.Controls.Add(occupiedLabel);

            var selectedBtn = new Button
            {
                Text = "41",
                Size = new Size(45, 35),
                Location = new Point(250, 40),
                Font = new Font("Be Vietnam Pro", 9, FontStyle.Bold),
                BackColor = Color.FromArgb(46, 204, 113),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Enabled = false
            };
            selectedBtn.FlatAppearance.BorderSize = 1;
            selectedBtn.FlatAppearance.BorderColor = Color.FromArgb(60, 60, 60);
            legendPanel.Controls.Add(selectedBtn);

            var selectedLabel = new Label
            {
                Text = "Đã chọn",
                Font = new Font("Be Vietnam Pro", 9),
                ForeColor = Color.White,
                Location = new Point(250, 78),
                Size = new Size(60, 20),
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleCenter
            };
            legendPanel.Controls.Add(selectedLabel);

            flpSeats.Controls.Add(legendPanel);
        }

        private void CreateNumberedSeatLayout(List<SeatInfo> seatInfos)
        {
            var groupedBySection = seatInfos.GroupBy(s => s.SectionName).OrderBy(g => g.Key).ToList();

            // Create horizontal container for all sections
            var sectionsContainer = new Panel
            {
                Size = new Size(flpSeats.Width - 40, 600), // Adjust height as needed
                BackColor = Color.Transparent,
                Margin = new Padding(0, 10, 0, 10),
                AutoScroll = true
            };

            int currentX = 20;
            foreach (var sectionGroup in groupedBySection)
            {
                var sectionSeats = sectionGroup.OrderBy(s => int.Parse(s.SeatNumber)).ToList();
                var sectionPanel = CreateHorizontalSectionPanel(sectionSeats, sectionGroup.Key);
                sectionPanel.Location = new Point(currentX, 20);
                sectionsContainer.Controls.Add(sectionPanel);

                currentX += sectionPanel.Width + 30; // 30px spacing between sections
            }

            flpSeats.Controls.Add(sectionsContainer);
        }

        private Panel CreateHorizontalSectionPanel(List<SeatInfo> seats, string sectionName)
        {
            // Get section info to determine proper layout
            var firstSeat = seats.FirstOrDefault();
            if (firstSeat == null) return new Panel();

            // Get section details from room sections
            var sections = ticketService.GetRoomSections(currentSchedule.room_id);
            var currentSection = sections.FirstOrDefault(s => s.section_name == sectionName);

            if (currentSection == null) return new Panel();

            int seatsPerRow = currentSection.seat_per_row;
            int numRows = currentSection.num_rows;

            // Calculate panel size
            int buttonWidth = 50;
            int buttonHeight = 45;
            int buttonSpacingX = 55;
            int buttonSpacingY = 50;

            var sectionPanel = new Panel
            {
                Size = new Size(seatsPerRow * buttonSpacingX + 40, numRows * buttonSpacingY + 90),
                BackColor = Color.FromArgb(35, 35, 35),
                BorderStyle = BorderStyle.FixedSingle,
                Tag = sectionName
            };

            // Add section header
            var sectionHeader = new Label
            {
                Text = $"🎫 DÃY {sectionName}",
                Font = new Font("Be Vietnam Pro", 12, FontStyle.Bold),
                ForeColor = Color.FromArgb(52, 152, 219),
                BackColor = Color.Transparent,
                Size = new Size(sectionPanel.Width - 20, 30),
                Location = new Point(10, 10),
                TextAlign = ContentAlignment.MiddleCenter
            };
            sectionPanel.Controls.Add(sectionHeader);

            // Create seats in proper grid layout (matching AddRoomForm)
            for (int row = 0; row < numRows; row++)
            {
                for (int col = 0; col < seatsPerRow; col++)
                {
                    int seatIndex = (row * seatsPerRow) + col;
                    if (seatIndex >= seats.Count) break;

                    var seatInfo = seats[seatIndex];
                    var seatButton = CreateNumberedSeatButton(seatInfo);
                    seatButton.Location = new Point(20 + (col * buttonSpacingX), 50 + (row * buttonSpacingY));
                    sectionPanel.Controls.Add(seatButton);
                }
            }

            // Remove section summary as requested

            return sectionPanel;
        }

        private Button CreateNumberedSeatButton(SeatInfo seatInfo)
        {
            var button = new Button
            {
                Text = seatInfo.SeatNumber,
                Size = new Size(50, 45),
                Margin = new Padding(2),
                Font = new Font("Be Vietnam Pro", 10, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Tag = seatInfo.GlobalSeatNumber,
                TextAlign = ContentAlignment.MiddleCenter
            };
            var seatLabel = $"{seatInfo.SectionName}{seatInfo.SeatNumber}";
            bool isOccupied = occupiedSeats.Contains(seatLabel);

            if (isOccupied)
            {
                if (seatInfo.IsVip)
                {
                    button.BackColor = Color.FromArgb(192, 57, 43);
                    button.ForeColor = Color.White;
                }
                else
                {
                    button.BackColor = Color.FromArgb(149, 165, 166);
                    button.ForeColor = Color.White;
                }
                button.Enabled = false;
                button.Cursor = Cursors.No;
            }
            else
            {
                if (seatInfo.IsVip)
                {
                    button.BackColor = Color.FromArgb(241, 196, 15);
                    button.ForeColor = Color.Black;
                }
                else
                {
                    button.BackColor = Color.FromArgb(52, 152, 219);
                    button.ForeColor = Color.White;
                }

                button.Click += NumberedSeatButton_Click;
                button.Cursor = Cursors.Hand;
            }

            button.FlatAppearance.BorderSize = 1;
            button.FlatAppearance.BorderColor = Color.FromArgb(60, 60, 60);
            button.FlatAppearance.MouseOverBackColor = Color.FromArgb(46, 204, 113);

            return button;
        }

        private void NumberedSeatButton_Click(object sender, EventArgs e)
        {
            var button = sender as Button;
            var sectionPanel = button.Parent as Panel;
            var sectionName = sectionPanel?.Tag?.ToString() ?? "Unknown";
            var seatNumber = button.Text.Replace("\n✔", "").Trim();

            var uniqueSeatId = $"{sectionName}{seatNumber}";

            if (selectedSeats.ContainsKey(uniqueSeatId))
            {
                DeselectSeat(uniqueSeatId, button);
            }
            else
            {
                SelectSeat(uniqueSeatId, button);
            }

            UpdateSelectedSeatsDisplay();
            UpdateTotalPriceDisplay();
            ValidateForm();
        }

        private bool IsSeatVipByNumber(string globalSeatNumber)
        {
            var seatInfos = ticketService.GenerateSeatLayoutBySections(currentSchedule.room_id);
            var seatInfo = seatInfos.FirstOrDefault(s => s.GlobalSeatNumber == globalSeatNumber);
            return seatInfo?.IsVip ?? false;
        }


        private void SelectSeat(string seatNumber, Button button)
        {
            System.Diagnostics.Debug.WriteLine($"SelectSeat called with seatNumber: {seatNumber}, button.Tag: {button.Tag}");
            selectedSeats[seatNumber] = 0;

            button.BackColor = Color.FromArgb(46, 204, 113);
            button.ForeColor = Color.White;
            var actualSeatNumber = seatNumber.Substring(1);
            bool isVip = IsSeatVipByNumber(actualSeatNumber);
            decimal seatPrice = ticketService.GetTicketPrice(currentSchedule.movie_id, isVip, 0);
            seatPrices[seatNumber] = seatPrice;
        }

        private void DeselectSeat(string seatNumber, Button button)
        {
            selectedSeats.Remove(seatNumber);
            seatPrices.Remove(seatNumber);
            ResetSeatButton(button, seatNumber);
        }

        private void LoadTicketTypeSelection()
        {
            flpTicketTypes.Controls.Clear();

            foreach (var seatNumber in selectedSeats.Keys.OrderBy(s => s))
            {
                var seatPanel = CreateSeatTicketTypePanel(seatNumber);
                flpTicketTypes.Controls.Add(seatPanel);
            }
        }

        private Panel CreateSeatTicketTypePanel(string seatNumber)
        {
            var panel = new Panel
            {
                Size = new Size(300, 120),
                BackColor = Color.FromArgb(35, 35, 35),
                Margin = new Padding(0, 0, 0, 15)
            };

            var actualSeatNumber = seatNumber.Substring(1);
            var isVip = IsSeatVipByNumber(actualSeatNumber);
            var displayText = $"Ghế {seatNumber}{(isVip ? " (VIP)" : "")}";

            var lblSeat = new Label
            {
                Text = displayText,
                Font = new Font("Be Vietnam Pro", 10F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(10, 10),
                Size = new Size(280, 25),
                BackColor = Color.Transparent
            };
            panel.Controls.Add(lblSeat);

            var cmbTicketType = new Guna.UI2.WinForms.Guna2ComboBox
            {
                BackColor = Color.Transparent,
                BorderRadius = 8,
                DrawMode = DrawMode.OwnerDrawFixed,
                DropDownStyle = ComboBoxStyle.DropDownList,
                FillColor = Color.FromArgb(40, 40, 40),
                FocusedColor = Color.FromArgb(52, 152, 219),
                Font = new Font("Be Vietnam Pro", 9F),
                ForeColor = Color.White,
                ItemHeight = 25,
                Location = new Point(10, 40),
                Size = new Size(280, 31),
                Tag = seatNumber
            };

            foreach (var type in ticketTypes)
            {
                cmbTicketType.Items.Add(type);
            }
            cmbTicketType.SelectedIndex = selectedSeats[seatNumber];
            cmbTicketType.SelectedIndexChanged += (s, e) => {
                var combo = s as Guna.UI2.WinForms.Guna2ComboBox;
                var seat = combo.Tag.ToString();
                selectedSeats[seat] = combo.SelectedIndex;

                var seatNum = seat.Substring(1);
                bool seatIsVip = IsSeatVipByNumber(seatNum);
                int ticketTypeId = ticketService.GetTicketTypeId(combo.SelectedIndex);
                decimal seatPrice = ticketService.GetTicketPrice(currentSchedule.movie_id, seatIsVip, ticketTypeId);
                seatPrices[seat] = seatPrice;

                var priceLabel = panel.Controls.OfType<Label>().FirstOrDefault(l => l.Tag?.ToString() == "Price");
                if (priceLabel != null)
                {
                    priceLabel.Text = $"Giá: {seatPrice:N0} VNĐ";
                }
            };
            panel.Controls.Add(cmbTicketType);
            bool isVipSeat = IsSeatVipByNumber(actualSeatNumber);
            int currentTicketTypeId = ticketService.GetTicketTypeId(selectedSeats[seatNumber]);
            decimal currentPrice = ticketService.GetTicketPrice(currentSchedule.movie_id, isVipSeat, currentTicketTypeId);

            var lblPrice = new Label
            {
                Text = $"Giá: {currentPrice:N0} VNĐ",
                Font = new Font("Be Vietnam Pro", 9F, FontStyle.Bold),
                ForeColor = Color.FromArgb(46, 204, 113),
                Location = new Point(10, 80),
                Size = new Size(280, 20),
                BackColor = Color.Transparent,
                Tag = "Price"
            };
            panel.Controls.Add(lblPrice);

            return panel;
        }

        private void UpdateSelectedSeatsDisplay()
        {
            if (selectedSeats.Count == 0)
            {
                lblSelectedSeat.Text = "Chưa chọn ghế";
                btnSelectTicketTypes.Enabled = false;
                return;
            }

            var seatDisplays = new List<string>();
            foreach (var seat in selectedSeats.Keys.OrderBy(s => s))
            {
                var actualSeatNumber = seat.Substring(1);
                var isVip = IsSeatVipByNumber(actualSeatNumber);
                var displayText = $"{seat}{(isVip ? "(VIP)" : "")}";
                seatDisplays.Add(displayText);
            }

            lblSelectedSeat.Text = $"Ghế đã chọn: {string.Join(", ", seatDisplays)} ({selectedSeats.Count} ghế)";
            btnSelectTicketTypes.Enabled = true;
        }

        private void UpdateTotalPriceDisplay()
        {
            decimal totalTicketPrice = seatPrices.Values.Sum();
            lblTotalPrice.Text = $"Tổng tiền vé: {totalTicketPrice:N0} VNĐ";
            lblFoodTotal.Text = $"Đồ ăn: {foodTotalAmount:N0} VNĐ";

            var grandTotal = totalTicketPrice + foodTotalAmount;
            btnPayment.Text = $"💳 Thanh Toán ({grandTotal:N0} VNĐ)";
        }

        private void ValidateForm()
        {
            bool isValid = selectedSeats.Count > 0 &&
                            cmbPaymentMethod.SelectedIndex >= 0 &&
                            seatPrices.Values.Sum() > 0;

            btnPayment.Enabled = isValid;
        }

        private void ResetSeatButton(Button button, string seatNumber)
        {
            var actualSeatNumber = seatNumber.Substring(1);
            bool isVip = IsSeatVipByNumber(actualSeatNumber);

            if (isVip)
            {
                button.BackColor = Color.FromArgb(241, 196, 15);
                button.ForeColor = Color.Black;
                button.Text = actualSeatNumber;
            }
            else
            {
                button.BackColor = Color.FromArgb(52, 152, 219);
                button.ForeColor = Color.White;
                button.Text = actualSeatNumber;
            }
        }

        private void btnSelectFood_Click(object sender, EventArgs e)
        {
            var foodSelectionForm = new WF_CinemaSummer2025.UIs.Food.FoodSelectionForm();
            if (foodSelectionForm.ShowDialog() == DialogResult.OK)
            {
                selectedFoodItems = foodSelectionForm.SelectedFoodItems;
                foodTotalAmount = foodSelectionForm.TotalAmount;
                UpdateTotalPriceDisplay();
            }
        }

        private void btnPayment_Click(object sender, EventArgs e)
        {
            btnPayment.Enabled = false;

            try
            {
                var totalTicketAmount = seatPrices.Values.Sum();
                var grandTotalAmount = totalTicketAmount + foodTotalAmount;
                var createdTickets = new List<ticket>();
                var currentOccupiedSeatLabels = ticketService.GetOccupiedSeatLabels(currentSchedule.schedule_id);

                var conflictingSeats = new List<string>();
                foreach (var seatNumber in selectedSeats.Keys)
                {
                    if (currentOccupiedSeatLabels.Contains(seatNumber))
                    {
                        conflictingSeats.Add(seatNumber);
                    }
                }

                if (conflictingSeats.Any())
                {
                    ErrorMessageForm.Show($"Các ghế sau đã được đặt bởi người khác: {string.Join(", ", conflictingSeats)}. Vui lòng chọn ghế khác.", false);
                    LoadSeatLayout();
                    btnPayment.Enabled = true;
                    return;
                }

                foreach (var seatEntry in selectedSeats)
                {
                    var seatNumber = seatEntry.Key;
                    var ticketTypeIndex = seatEntry.Value;
                    var seatLabel = seatNumber;
                    var seatPrice = seatPrices[seatNumber];
                    ticketService.CleanupUnpaidTickets(currentSchedule.schedule_id, seatLabel);
                    // Don't include food cost in ticket price - food orders are tracked separately in MongoDB
                    var ticketTotalPrice = seatPrice;

                    var newTicket = new ticket
                    {
                        schedule_id = currentSchedule.schedule_id,
                        seat_label = seatLabel,
                        ticket_type_id = ticketService.GetTicketTypeId(ticketTypeIndex),
                        payment = ticketService.GetPaymentMethodId(cmbPaymentMethod.SelectedIndex),
                        price = ticketTotalPrice,
                        ispaid = false,
                        staff_id = currentUser.user_id?.Length > 8 ? currentUser.user_id.Substring(0, 8) : currentUser.user_id,
                        customer_id = null
                    };

                    var result = ticketService.AddTicketWithError(newTicket);
                    if (result.success)
                    {
                        createdTickets.Add(newTicket);
                    }
                    else
                    {
                        foreach (var createdTicket in createdTickets)
                        {
                            ticketService.DeleteTicket(createdTicket.ticket_id);
                        }

                        var errorMsg = string.IsNullOrEmpty(result.errorMessage) ?
                            $"Lỗi khi tạo vé cho ghế {seatNumber}. Vui lòng kiểm tra thông tin và thử lại." :
                            $"Lỗi khi tạo vé cho ghế {seatNumber}: {result.errorMessage}";
                        ErrorMessageForm.Show(errorMsg, false);
                        btnPayment.Enabled = true;
                        return;
                    }
                }
                if (createdTickets.Any())
                {
                    if (cmbPaymentMethod.SelectedIndex == 1)
                    {
                        this.Hide();

                        try
                        {
                            var seatLabels = selectedSeats.Keys.OrderBy(s => s).ToList();
                            var seatDisplayText = string.Join(", ", seatLabels);

                            var payosTicket = new ticket
                            {
                                ticket_id = createdTickets.First().ticket_id,
                                schedule_id = currentSchedule.schedule_id,
                                seat_label = seatDisplayText,
                                ticket_type_id = 0,
                                payment = ticketService.GetPaymentMethodId(cmbPaymentMethod.SelectedIndex),
                                price = totalTicketAmount, // Only ticket amount, food is handled separately
                                ispaid = false,
                                staff_id = currentUser.user_id?.Length > 8 ? currentUser.user_id.Substring(0, 8) : currentUser.user_id,
                                customer_id = null
                            };
                            var payosForm = new PayOSPaymentForm(payosTicket, $"Khách hàng ({selectedSeats.Count} vé)", selectedFoodItems, totalTicketAmount, createdTickets);
                            var payosResult = payosForm.ShowDialog();

                            if (payosResult == DialogResult.OK)
                            {
                                this.DialogResult = DialogResult.OK;
                                this.Close();
                            }
                            else
                            {
                                this.Show();
                                this.BringToFront();

                                if (payosResult == DialogResult.Cancel)
                                {
                                    try
                                    {
                                        foreach (var ticket in createdTickets)
                                        {
                                            ticketService.DeleteTicket(ticket.ticket_id);
                                        }
                                        ErrorMessageForm.Show("Thanh toán đã bị hủy. Tất cả vé đã được xóa.", false);
                                    }
                                    catch (Exception deleteEx)
                                    {
                                        ErrorMessageForm.Show($"Thanh toán bị hủy nhưng không thể xóa vé: {deleteEx.Message}", false);
                                    }
                                }

                                btnPayment.Enabled = true;
                                LoadSeatLayout();
                            }
                        }
                        catch (Exception ex)
                        {
                            this.Show();
                            this.BringToFront();
                            try
                            {
                                foreach (var ticket in createdTickets)
                                {
                                    ticketService.DeleteTicket(ticket.ticket_id);
                                }
                            }
                            catch (Exception deleteEx)
                            {
                                System.Diagnostics.Debug.WriteLine($"Failed to delete tickets after PayOS error: {deleteEx.Message}");
                            }

                            btnPayment.Enabled = true;
                            LoadSeatLayout();

                            ErrorMessageForm.Show($"Lỗi khi mở form thanh toán: {ex.Message}", false);
                        }
                    }
                    else
                    {
                        bool allUpdated = true;
                        foreach (var ticket in createdTickets)
                        {
                            if (!ticketService.UpdateTicketPaymentStatus(ticket.ticket_id, true))
                            {
                                allUpdated = false;
                                break;
                            }
                        }

                        if (allUpdated)
                        {
                            // Create food order for cash payment
                            if (selectedFoodItems.Count > 0)
                            {
                                try
                                {
                                    var foodOrder = new FoodOrder
                                    {
                                        CustomerName = $"Khách hàng ({selectedSeats.Count} vé)",
                                        CustomerPhone = "",
                                        Items = selectedFoodItems,
                                        TotalAmount = foodTotalAmount,
                                        Status = "Completed",
                                        StaffId = currentUser.user_id?.Length > 8 ? currentUser.user_id.Substring(0, 8) : currentUser.user_id,
                                        PaymentMethod = "Tiền mặt",
                                        IsPaid = true
                                    };

                                    var foodOrderResult = foodService.AddFoodOrder(foodOrder);
                                    if (string.IsNullOrEmpty(foodOrderResult))
                                    {
                                        System.Diagnostics.Debug.WriteLine("Warning: Failed to create food order for cash payment");
                                    }
                                    else
                                    {
                                        System.Diagnostics.Debug.WriteLine($"Food order created successfully: {foodOrderResult}");
                                    }
                                }
                                catch (Exception foodEx)
                                {
                                    System.Diagnostics.Debug.WriteLine($"Error creating food order: {foodEx.Message}");
                                    // Don't fail the entire transaction for food order error
                                }
                            }

                            ErrorMessageForm.Show($"Đã tạo thành công {createdTickets.Count} vé!", true);
                            this.DialogResult = DialogResult.OK;
                            this.Close();
                        }
                        else
                        {
                            ErrorMessageForm.Show("Lỗi khi cập nhật trạng thái thanh toán cho một số vé.", false);
                            btnPayment.Enabled = true;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorMessageForm.Show($"Lỗi khi tạo vé: {ex.Message}", false);
                btnPayment.Enabled = true;
            }
            finally
            {
                if (this.DialogResult == DialogResult.None)
                {
                    ValidateForm();
                }
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            cmbPaymentMethod.SelectedIndexChanged += (s, ev) => ValidateForm();
        }


        private void btnBackToTicketInfo_Click(object sender, EventArgs e)
        {
            ShowTicketInfo();
        }

        private void panelHeader_Paint(object sender, PaintEventArgs e)
        {

        }

        private void AddTicketForm_Load(object sender, EventArgs e)
        {
            guna2VScrollBar1.BindingContainer = flpSeats;
            guna2VScrollBar1.AutoScroll = true;
            guna2VScrollBar2.BindingContainer = flpTicketTypes;
            guna2VScrollBar2.AutoScroll = true;
        }
    }
}