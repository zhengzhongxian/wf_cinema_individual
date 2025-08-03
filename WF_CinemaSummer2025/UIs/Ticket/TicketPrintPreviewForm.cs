using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.IO;
using System.Windows.Forms;
using iTextSharp.text;
using iTextSharp.text.pdf;
using Font = iTextSharp.text.Font;
using Image = iTextSharp.text.Image;

namespace WF_CinemaSummer2025.UIs.Ticket
{
    public partial class TicketPrintPreviewForm : Form
    {
        private string ticketContent;
        private string ticketId;

        public TicketPrintPreviewForm(string content, string ticketId = "")
        {
            // Validate input parameters
            if (string.IsNullOrEmpty(content))
            {
                throw new ArgumentException("Nội dung vé không được để trống", nameof(content));
            }

            this.ticketContent = content;
            this.ticketId = ticketId ?? "";

            try
            {
                SetupForm();
                CreateControls();

                // Add global exception handler for this form
                Application.ThreadException += Application_ThreadException;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error initializing TicketPrintPreviewForm: {ex.Message}");
                throw;
            }
        }

        private void Application_ThreadException(object sender, System.Threading.ThreadExceptionEventArgs e)
        {
            System.Diagnostics.Debug.WriteLine($"Unhandled exception in TicketPrintPreviewForm: {e.Exception.Message}");
            System.Diagnostics.Debug.WriteLine($"Stack trace: {e.Exception.StackTrace}");
        }

        private void SetupForm()
        {
            this.Text = "🖨️ Xem trước vé";
            this.Size = new Size(850, 650);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.FromArgb(33, 42, 57);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
        }

        private void CreateControls()
        {
            // Create main panel
            var mainPanel = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(15, 10, 15, 15),
                BackColor = Color.FromArgb(33, 42, 57)
            };

            // Create title label
            var titleLabel = new Label
            {
                Text = "🖨️ Xem trước vé",
                Font = new System.Drawing.Font("Be Vietnam Pro", 16F, FontStyle.Bold),
                ForeColor = Color.White,
                Dock = DockStyle.Top,
                Height = 45,
                TextAlign = ContentAlignment.MiddleCenter
            };

            // Create container panel để center ticket
            var containerPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(33, 42, 57)
            };

            // Create ticket panel với kích thước cố định như vé thật
            var ticketPanel = new Panel
            {
                Size = new Size(400, 500),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Anchor = AnchorStyles.None
            };

            // Tính toán vị trí center
            ticketPanel.Location = new Point(
                (containerPanel.Width - ticketPanel.Width) / 2,
                (containerPanel.Height - ticketPanel.Height) / 2
            );

            // Create custom ticket content panel
            var ticketContentPanel = new TicketContentPanel(ticketContent)
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White
            };

            // Create button panel
            var buttonPanel = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 60,
                BackColor = Color.FromArgb(33, 42, 57)
            };

            // Create export PDF button
            var btnExportPDF = new Guna.UI2.WinForms.Guna2GradientButton
            {
                Text = "💾 Xuất vé",
                Size = new Size(160, 40),
                Location = new Point(20, 10),
                BorderRadius = 8,
                FillColor = Color.FromArgb(193, 17, 25),
                FillColor2 = Color.FromArgb(155, 13, 20),
                Font = new System.Drawing.Font("Be Vietnam Pro", 10F, FontStyle.Bold),
                ForeColor = Color.White
            };
            btnExportPDF.Click += BtnExportPDF_Click;

            // Create close button
            var btnClose = new Guna.UI2.WinForms.Guna2Button
            {
                Text = "❌ Đóng",
                Size = new Size(140, 40),
                Location = new Point(190, 10),
                BorderRadius = 8,
                FillColor = Color.FromArgb(149, 165, 166),
                Font = new System.Drawing.Font("Be Vietnam Pro", 10F, FontStyle.Bold),
                ForeColor = Color.White
            };
            btnClose.Click += BtnClose_Click;

            // Add controls to panels
            ticketPanel.Controls.Add(ticketContentPanel);
            containerPanel.Controls.Add(ticketPanel);
            buttonPanel.Controls.Add(btnExportPDF);
            buttonPanel.Controls.Add(btnClose);

            // Handle resize để center ticket panel
            containerPanel.Resize += (s, e) =>
            {
                ticketPanel.Location = new Point(
                    (containerPanel.Width - ticketPanel.Width) / 2,
                    (containerPanel.Height - ticketPanel.Height) / 2
                );
            };

            // Add theo thứ tự: title -> container -> buttons
            mainPanel.Controls.Add(buttonPanel);
            mainPanel.Controls.Add(containerPanel);
            mainPanel.Controls.Add(titleLabel);

            this.Controls.Add(mainPanel);
        }

        private void BtnExportPDF_Click(object sender, EventArgs e)
        {
            try
            {
                SaveFileDialog saveDialog = new SaveFileDialog
                {
                    Filter = "PNG files (*.png)|*.png|PDF files (*.pdf)|*.pdf",
                    DefaultExt = "png",
                    FileName = $"Ticket_{ticketId}_{DateTime.Now:yyyyMMdd_HHmmss}"
                };

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    bool exportSuccess = false;

                    try
                    {
                        if (saveDialog.FilterIndex == 1) // PNG
                        {
                            System.Diagnostics.Debug.WriteLine("User selected PNG export");
                            CreateImageTicket(saveDialog.FileName);
                            exportSuccess = true;
                        }
                        else // PDF
                        {
                            System.Diagnostics.Debug.WriteLine("User selected PDF export");

                            // Wrap PDF creation in additional try-catch
                            try
                            {
                                CreatePDF(saveDialog.FileName);

                                // Verify file was created successfully
                                if (System.IO.File.Exists(saveDialog.FileName))
                                {
                                    var fileInfo = new System.IO.FileInfo(saveDialog.FileName);
                                    if (fileInfo.Length > 0)
                                    {
                                        System.Diagnostics.Debug.WriteLine($"PDF created successfully: {fileInfo.Length} bytes");
                                        exportSuccess = true;
                                    }
                                    else
                                    {
                                        throw new Exception("PDF file được tạo nhưng rỗng");
                                    }
                                }
                                else
                                {
                                    throw new Exception("PDF file không được tạo");
                                }
                            }
                            catch (Exception pdfEx)
                            {
                                System.Diagnostics.Debug.WriteLine($"PDF creation failed: {pdfEx.Message}");

                                // Try to clean up partial file
                                try
                                {
                                    if (System.IO.File.Exists(saveDialog.FileName))
                                    {
                                        System.IO.File.Delete(saveDialog.FileName);
                                    }
                                }
                                catch { /* Ignore cleanup errors */ }

                                throw new Exception($"Không thể tạo PDF: {pdfEx.Message}", pdfEx);
                            }
                        }

                        if (exportSuccess)
                        {
                            System.Diagnostics.Debug.WriteLine("Export completed successfully");
                        }
                    }
                    catch (Exception exportEx)
                    {
                        System.Diagnostics.Debug.WriteLine($"Export failed: {exportEx.Message}");
                        System.Diagnostics.Debug.WriteLine($"Export error stack trace: {exportEx.StackTrace}");

                        MessageBox.Show($"Lỗi khi xuất vé: {exportEx.Message}", "Lỗi",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return; // Don't show success message or set DialogResult
                    }

                    if (exportSuccess)
                    {
                        MessageBox.Show("Xuất vé thành công!", "Thành công",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // Set dialog result to OK after successful export
                        this.DialogResult = DialogResult.OK;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi xuất vé: {ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                System.Diagnostics.Debug.WriteLine($"PDF Export Error: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"Stack trace: {ex.StackTrace}");
            }
        }

        private void BtnClose_Click(object sender, EventArgs e)
        {
            try
            {
                this.DialogResult = DialogResult.Cancel;
                this.Close();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error closing form: {ex.Message}");
                this.Close();
            }
        }



        private void CreatePDF(string filePath)
        {
            Document document = null;
            PdfWriter writer = null;
            FileStream fileStream = null;

            try
            {
                System.Diagnostics.Debug.WriteLine("=== Starting PDF Creation ===");

                // Kiểm tra ticketContent trước khi xử lý
                if (string.IsNullOrEmpty(ticketContent))
                {
                    throw new ArgumentException("Nội dung vé không hợp lệ");
                }
                System.Diagnostics.Debug.WriteLine($"TicketContent length: {ticketContent.Length}");

                // Kiểm tra đường dẫn file
                if (string.IsNullOrEmpty(filePath))
                {
                    throw new ArgumentException("Đường dẫn file không hợp lệ");
                }
                System.Diagnostics.Debug.WriteLine($"Output file path: {filePath}");

                // Tạo thư mục nếu chưa tồn tại
                var directory = System.IO.Path.GetDirectoryName(filePath);
                if (!string.IsNullOrEmpty(directory) && !System.IO.Directory.Exists(directory))
                {
                    System.IO.Directory.CreateDirectory(directory);
                }

                // Specify the full namespace for iTextSharp's Rectangle to resolve ambiguity
                System.Diagnostics.Debug.WriteLine("Creating document...");
                iTextSharp.text.Rectangle pageSize = new iTextSharp.text.Rectangle(350f, 500f);
                document = new Document(pageSize, 20, 20, 20, 20);

                // Tạo FileStream trước
                System.Diagnostics.Debug.WriteLine("Creating file stream...");
                fileStream = new FileStream(filePath, FileMode.Create, FileAccess.Write);

                // Tạo PDF writer với error handling
                System.Diagnostics.Debug.WriteLine("Creating PDF writer...");
                try
                {
                    writer = PdfWriter.GetInstance(document, fileStream);
                }
                catch (Exception writerEx)
                {
                    System.Diagnostics.Debug.WriteLine($"Writer creation warning (continuing): {writerEx.Message}");
                    // Thử lại một lần nữa
                    writer = PdfWriter.GetInstance(document, fileStream);
                }

                System.Diagnostics.Debug.WriteLine("Opening document...");
                document.Open();

                // Đăng ký fonts với error handling - SKIP này vì có thể gây lỗi
                System.Diagnostics.Debug.WriteLine("Skipping font registration to avoid issues...");

                // Tạo fonts với fallback - sử dụng fonts cơ bản
                System.Diagnostics.Debug.WriteLine("Creating fonts...");
                Font titleFont = GetSafeFont(FontFactory.HELVETICA_BOLD, 16, BaseColor.RED);
                Font headerFont = GetSafeFont(FontFactory.HELVETICA_BOLD, 11, BaseColor.BLACK);
                Font contentFont = GetSafeFont(FontFactory.HELVETICA, 9, BaseColor.BLACK);
                Font footerFont = GetSafeFont(FontFactory.HELVETICA_BOLD, 11, new BaseColor(0, 100, 0));

                System.Diagnostics.Debug.WriteLine("Fonts created successfully");

                // Thêm tiêu đề
                System.Diagnostics.Debug.WriteLine("Adding title...");
                Paragraph title = new Paragraph("VÉ XEM PHIM - HCMUE CINEMA", titleFont);
                title.Alignment = Element.ALIGN_CENTER;
                document.Add(title);
                System.Diagnostics.Debug.WriteLine("Title added successfully");

                // Thêm đường kẻ ngang - sử dụng cách đơn giản hơn
                System.Diagnostics.Debug.WriteLine("Adding separator line...");
                try
                {
                    Paragraph line = new Paragraph("═══════════════════════════════════════", contentFont);
                    line.Alignment = Element.ALIGN_CENTER;
                    document.Add(line);
                }
                catch (Exception lineEx)
                {
                    System.Diagnostics.Debug.WriteLine($"Error adding separator line: {lineEx.Message}");
                    // Continue without line separator
                }

                // Xử lý nội dung vé
                System.Diagnostics.Debug.WriteLine("Processing ticket content...");
                string[] lines = ticketContent.Split('\n');
                System.Diagnostics.Debug.WriteLine($"Content split into {lines.Length} lines");

                int lineCount = 0;
                foreach (string lineContent in lines)
                {
                    try
                    {
                        lineCount++;
                        System.Diagnostics.Debug.WriteLine($"Processing line {lineCount}: {lineContent?.Substring(0, Math.Min(50, lineContent?.Length ?? 0))}...");

                        if (string.IsNullOrWhiteSpace(lineContent)) continue;

                        string cleanLine = lineContent
                            .Replace("╔", "").Replace("╗", "").Replace("║", "")
                            .Replace("╠", "").Replace("╣", "").Replace("╚", "")
                            .Replace("╝", "").Replace("═", "")
                            .Replace("🎬", "").Replace("🎭", "").Replace("🎪", "")
                            .Replace("🎫", "").Replace("🎟", "").Replace("📽", "")
                            .Replace("⏰", "").Replace("💰", "").Replace("💳", "")
                            .Replace("📅", "").Replace("🎊", "").Replace("🎉", "")
                            .Trim();

                        if (string.IsNullOrWhiteSpace(cleanLine)) continue;

                        Paragraph paragraph = null;

                        if (cleanLine.Contains("VÉ XEM PHIM") || cleanLine.Contains("CINEMA"))
                        {
                            paragraph = new Paragraph(cleanLine, titleFont);
                            paragraph.Alignment = Element.ALIGN_CENTER;
                        }
                        else if (cleanLine.Contains("CHÚC BẠN") || cleanLine.Contains("Vui lòng"))
                        {
                            paragraph = new Paragraph(cleanLine, footerFont);
                            paragraph.Alignment = Element.ALIGN_CENTER;
                        }
                        else if (cleanLine.Contains("Phim:") || cleanLine.Contains("Suất chiếu:") ||
                                 cleanLine.Contains("Ghế:") || cleanLine.Contains("Giá vé:"))
                        {
                            paragraph = new Paragraph(cleanLine, headerFont);
                        }
                        else
                        {
                            paragraph = new Paragraph(cleanLine, contentFont);
                        }

                        if (paragraph != null)
                        {
                            document.Add(paragraph);
                            System.Diagnostics.Debug.WriteLine($"Line {lineCount} added successfully");
                        }
                    }
                    catch (Exception lineEx)
                    {
                        System.Diagnostics.Debug.WriteLine($"Error processing line {lineCount}: {lineEx.Message}");
                        // Continue with next line
                    }
                }

                // Thêm đường kẻ ngang cuối
                System.Diagnostics.Debug.WriteLine("Adding final separator...");
                try
                {
                    Paragraph finalLine = new Paragraph("═══════════════════════════════════════", contentFont);
                    finalLine.Alignment = Element.ALIGN_CENTER;
                    document.Add(finalLine);
                }
                catch (Exception finalLineEx)
                {
                    System.Diagnostics.Debug.WriteLine($"Error adding final separator: {finalLineEx.Message}");
                }

                // Thêm footer
                System.Diagnostics.Debug.WriteLine("Adding footer...");
                try
                {
                    Paragraph footer = new Paragraph("Cảm ơn bạn đã chọn Hcmue Cinema!", footerFont);
                    footer.Alignment = Element.ALIGN_CENTER;
                    document.Add(footer);
                }
                catch (Exception footerEx)
                {
                    System.Diagnostics.Debug.WriteLine($"Error adding footer: {footerEx.Message}");
                }

                // Thêm ngày xuất
                System.Diagnostics.Debug.WriteLine("Adding date footer...");
                try
                {
                    Paragraph dateFooter = new Paragraph($"Ngày xuất: {DateTime.Now:dd/MM/yyyy HH:mm}", contentFont);
                    dateFooter.Alignment = Element.ALIGN_RIGHT;
                    document.Add(dateFooter);
                }
                catch (Exception dateEx)
                {
                    System.Diagnostics.Debug.WriteLine($"Error adding date footer: {dateEx.Message}");
                }

                System.Diagnostics.Debug.WriteLine("PDF content creation completed successfully");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"=== PDF Creation Error ===");
                System.Diagnostics.Debug.WriteLine($"Error: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"Stack trace: {ex.StackTrace}");
                if (ex.InnerException != null)
                {
                    System.Diagnostics.Debug.WriteLine($"Inner exception: {ex.InnerException.Message}");
                }
                throw new Exception($"Lỗi khi tạo PDF: {ex.Message}", ex);
            }
            finally
            {
                System.Diagnostics.Debug.WriteLine("=== PDF Cleanup ===");
                try
                {
                    if (document != null && document.IsOpen())
                    {
                        System.Diagnostics.Debug.WriteLine("Closing document...");
                        document.Close();
                        System.Diagnostics.Debug.WriteLine("Document closed successfully");
                    }
                }
                catch (Exception docEx)
                {
                    System.Diagnostics.Debug.WriteLine($"Document close warning (PDF already created): {docEx.Message}");
                    // Không throw exception vì PDF đã được tạo thành công
                }

                try
                {
                    writer?.Close();
                    System.Diagnostics.Debug.WriteLine("Writer closed");
                }
                catch (Exception writerEx)
                {
                    System.Diagnostics.Debug.WriteLine($"Error closing writer: {writerEx.Message}");
                }

                try
                {
                    fileStream?.Close();
                    fileStream?.Dispose();
                    System.Diagnostics.Debug.WriteLine("FileStream closed and disposed");
                }
                catch (Exception streamEx)
                {
                    System.Diagnostics.Debug.WriteLine($"Error closing file stream: {streamEx.Message}");
                }

                System.Diagnostics.Debug.WriteLine("=== PDF Creation Process Completed ===");

                // Kiểm tra xem file có được tạo thành công không
                try
                {
                    if (System.IO.File.Exists(filePath))
                    {
                        var fileInfo = new System.IO.FileInfo(filePath);
                        System.Diagnostics.Debug.WriteLine($"PDF file created successfully: {filePath}");
                        System.Diagnostics.Debug.WriteLine($"File size: {fileInfo.Length} bytes");

                        if (fileInfo.Length == 0)
                        {
                            throw new Exception("PDF file được tạo nhưng rỗng");
                        }
                    }
                    else
                    {
                        throw new Exception("PDF file không được tạo");
                    }
                }
                catch (Exception fileCheckEx)
                {
                    System.Diagnostics.Debug.WriteLine($"File validation error: {fileCheckEx.Message}");
                    throw;
                }
            }
        }

        private Font GetSafeFont(string fontName, float size, BaseColor color)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine($"Creating font: {fontName}, size: {size}");

                // Sử dụng cách tạo font đơn giản nhất
                Font font = null;

                // Thử tạo font với tên được yêu cầu
                try
                {
                    font = FontFactory.GetFont(fontName, size, color);
                    if (font != null)
                    {
                        System.Diagnostics.Debug.WriteLine($"Font created successfully: {fontName}");
                        return font;
                    }
                }
                catch (Exception fontEx)
                {
                    System.Diagnostics.Debug.WriteLine($"Error creating font {fontName}: {fontEx.Message}");
                }

                // Fallback 1: Thử HELVETICA
                try
                {
                    font = FontFactory.GetFont(FontFactory.HELVETICA, size, color);
                    if (font != null)
                    {
                        System.Diagnostics.Debug.WriteLine("Using HELVETICA fallback");
                        return font;
                    }
                }
                catch (Exception helveticaEx)
                {
                    System.Diagnostics.Debug.WriteLine($"Error creating HELVETICA font: {helveticaEx.Message}");
                }

                // Fallback 2: Tạo font cơ bản nhất
                try
                {
                    font = FontFactory.GetFont(FontFactory.HELVETICA, 12, BaseColor.BLACK);
                    System.Diagnostics.Debug.WriteLine("Using basic fallback font");
                    return font;
                }
                catch (Exception basicEx)
                {
                    System.Diagnostics.Debug.WriteLine($"Error creating basic font: {basicEx.Message}");
                }

                // Fallback cuối cùng: tạo font mặc định với iTextSharp syntax đúng
                System.Diagnostics.Debug.WriteLine("Creating default font as last resort");
                return new Font(iTextSharp.text.Font.FontFamily.HELVETICA, 12, iTextSharp.text.Font.NORMAL, BaseColor.BLACK);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Critical font creation error: {ex.Message}");
                // Return a basic font as absolute fallback với iTextSharp syntax đúng
                return new Font(iTextSharp.text.Font.FontFamily.HELVETICA, 12, iTextSharp.text.Font.NORMAL, BaseColor.BLACK);
            }
        }

        private void CreateImageTicket(string filePath)
        {
            try
            {
                // Kiểm tra ticketContent trước khi xử lý
                if (string.IsNullOrEmpty(ticketContent))
                {
                    throw new ArgumentException("Nội dung vé không hợp lệ");
                }

                int width = 600;
                int height = 800;

                using (Bitmap bitmap = new Bitmap(width, height))
                using (Graphics graphics = Graphics.FromImage(bitmap))
                {
                graphics.Clear(Color.White);

                System.Drawing.Font titleFont = new System.Drawing.Font("Arial", 16, FontStyle.Bold);
                System.Drawing.Font contentFont = new System.Drawing.Font("Arial", 10, FontStyle.Regular);
                System.Drawing.Font headerFont = new System.Drawing.Font("Arial", 12, FontStyle.Bold);

                SolidBrush blackBrush = new SolidBrush(Color.Black);
                SolidBrush redBrush = new SolidBrush(Color.FromArgb(193, 17, 25));

                string title = "VÉ XEM PHIM - HCMUE CINEMA";
                SizeF titleSize = graphics.MeasureString(title, titleFont);
                graphics.DrawString(title, titleFont, redBrush, (width - titleSize.Width) / 2, 20);

                graphics.DrawLine(new Pen(Color.Black, 2), 50, 60, width - 50, 60);

                float yPosition = 80;
                string[] lines = ticketContent.Split('\n');

                foreach (string line in lines)
                {
                    if (!string.IsNullOrWhiteSpace(line))
                    {
                        string cleanLine = line.Replace("╔", "").Replace("╗", "").Replace("║", "")
                                             .Replace("╠", "").Replace("╣", "").Replace("╚", "")
                                             .Replace("╝", "").Replace("═", "")
                                             .Replace("🎬", "").Replace("💺", "").Replace("⏰", "")
                                             .Replace("💰", "").Replace("🎉", "").Replace("🎫", "")
                                             .Replace("🚫", "X").Replace("📄", "").Replace("💾", "")
                                             .Trim();

                        if (!string.IsNullOrWhiteSpace(cleanLine))
                        {
                            var font = cleanLine.Contains("VÉ XEM PHIM") || cleanLine.Contains("CINEMA") || cleanLine.Contains("CHÚC BẠN") ? headerFont : contentFont;
                            var brush = cleanLine.Contains("VÉ XEM PHIM") || cleanLine.Contains("CINEMA") || cleanLine.Contains("CHÚC BẠN") ? redBrush : blackBrush;

                            graphics.DrawString(cleanLine, font, brush, 50, yPosition);
                            yPosition += font.Height + 5;

                            if (yPosition > height - 100) break;
                        }
                    }
                }

                graphics.DrawLine(new Pen(Color.Black, 2), 50, yPosition + 10, width - 50, yPosition + 10);
                yPosition += 30;

                string footer = "Cảm ơn bạn đã chọn Hcmue Cinema!";
                SizeF footerSize = graphics.MeasureString(footer, headerFont);
                graphics.DrawString(footer, headerFont, redBrush, (width - footerSize.Width) / 2, yPosition);

                yPosition += 30;
                string dateFooter = $"Ngày xuất: {DateTime.Now:dd/MM/yyyy HH:mm:ss}";
                SizeF dateSize = graphics.MeasureString(dateFooter, contentFont);
                graphics.DrawString(dateFooter, contentFont, blackBrush, width - dateSize.Width - 50, yPosition);

                bitmap.Save(filePath, System.Drawing.Imaging.ImageFormat.Png);

                    titleFont.Dispose();
                    contentFont.Dispose();
                    headerFont.Dispose();
                    blackBrush.Dispose();
                    redBrush.Dispose();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Image Creation Error: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"Stack trace: {ex.StackTrace}");
                throw new Exception($"Lỗi khi tạo hình ảnh vé: {ex.Message}", ex);
            }
        }

        // Override OnFormClosed để đảm bảo cleanup đúng cách
        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            try
            {
                // Cleanup any resources if needed
                System.Diagnostics.Debug.WriteLine("TicketPrintPreviewForm closed successfully");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error during form close: {ex.Message}");
            }
            finally
            {
                base.OnFormClosed(e);
            }
        }
    }

    // Custom panel để vẽ nội dung vé đẹp
    public class TicketContentPanel : Panel
    {
        private string ticketContent;
        private System.Drawing.Font titleFont;
        private System.Drawing.Font contentFont;
        private System.Drawing.Font headerFont;

        public TicketContentPanel(string content)
        {
            this.ticketContent = content;
            this.SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.DoubleBuffer, true);

            titleFont = new System.Drawing.Font("Be Vietnam Pro", 14F, FontStyle.Bold);
            headerFont = new System.Drawing.Font("Be Vietnam Pro", 11F, FontStyle.Bold);
            contentFont = new System.Drawing.Font("Be Vietnam Pro", 9F, FontStyle.Regular);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            g.FillRectangle(Brushes.White, this.ClientRectangle);

            string[] lines = ticketContent.Split('\n');
            float y = 20;
            float leftMargin = 20;

            foreach (string line in lines)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;

                string cleanLine = line.Replace("╔", "").Replace("╗", "").Replace("║", "")
                                     .Replace("╠", "").Replace("╣", "").Replace("╚", "")
                                     .Replace("╝", "").Replace("═", "")
                                     .Replace("🎬", "").Replace("🎭", "").Replace("🎪", "")
                                     .Replace("🎫", "").Replace("🎟", "").Replace("📽", "")
                                     .Replace("⏰", "").Replace("💰", "").Replace("💳", "")
                                     .Replace("📅", "").Replace("🎊", "").Replace("🎉", "")
                                     .Trim();

                if (string.IsNullOrWhiteSpace(cleanLine)) continue;

                System.Drawing.Font currentFont = contentFont;
                Brush currentBrush = Brushes.Black;

                if (cleanLine.Contains("VÉ XEM PHIM") || cleanLine.Contains("CINEMA"))
                {
                    currentFont = titleFont;
                    currentBrush = Brushes.DarkBlue;
                    SizeF titleSize = g.MeasureString(cleanLine, currentFont);
                    float centerX = (this.Width - titleSize.Width) / 2;
                    g.DrawString(cleanLine, currentFont, currentBrush, centerX, y);
                }
                else if (cleanLine.Contains("CHÚC BẠN") || cleanLine.Contains("Vui lòng"))
                {
                    currentFont = headerFont;
                    currentBrush = Brushes.DarkGreen;
                    SizeF footerSize = g.MeasureString(cleanLine, currentFont);
                    float centerX = (this.Width - footerSize.Width) / 2;
                    g.DrawString(cleanLine, currentFont, currentBrush, centerX, y);
                }
                else
                {
                    g.DrawString(cleanLine, currentFont, currentBrush, leftMargin, y);
                }

                y += currentFont.Height + 5;
            }

            using (Pen borderPen = new Pen(Color.DarkGray, 2))
            {
                g.DrawRectangle(borderPen, 1, 1, this.Width - 3, this.Height - 3);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                titleFont?.Dispose();
                headerFont?.Dispose();
                contentFont?.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}