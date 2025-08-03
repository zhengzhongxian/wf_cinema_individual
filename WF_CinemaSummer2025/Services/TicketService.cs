﻿using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using WF_CinemaSummer2025.OModels;
using WF_CinemaSummer2025.Repositories;

namespace WF_CinemaSummer2025.Services
{
    public class TicketService
    {
        private readonly demo_wfsummerEntities context;

        public TicketService()
        {
            context = new demo_wfsummerEntities();
        }

        public List<ticket> GetTicketsBySchedule(Guid scheduleId)
        {
            return context.tickets
                .Include("customer")
                .Include("user")
                .Include("schedule")
                .Where(t => t.schedule_id == scheduleId)
                .OrderBy(t => t.seat_label)
                .ToList();
        }

        public async Task<List<ticket>> GetAllTicketsAsync()
        {
            return await context.tickets
                .Include("customer")
                .Include("user")
                .Include("schedule")
                .ToListAsync();
        }

        public List<ticket> GetAllTicketsSync()
        {
            return context.tickets
                .Include("customer")
                .Include("user")
                .Include("schedule")
                .ToList();
        }

        private string ConvertGlobalNumberToSeatLabel(int globalSeatNumber)
        {
            try
            {
                int seatsPerRow = 10;
                int rowIndex = (globalSeatNumber - 1) / seatsPerRow;
                int seatInRow = ((globalSeatNumber - 1) % seatsPerRow) + 1;

                char rowLetter = (char)('A' + rowIndex);
                return $"{rowLetter}{seatInRow}";
            }
            catch
            {
                return globalSeatNumber.ToString();
            }
        }

        public List<string> GetOccupiedSeatLabels(Guid scheduleId)
        {
            return context.tickets
                .Where(t => t.schedule_id == scheduleId && t.ispaid == true)
                .Select(t => t.seat_label)
                .ToList();
        }

        public decimal GetTicketPrice(Guid movieId, bool isVip, int ticketTypeId)
        {
            var price = context.prices
                .FirstOrDefault(p => p.movie_id == movieId && p.is_vip == isVip && p.ticket_type_id == ticketTypeId);

            return price?.price_value ?? 0;
        }

        public (bool success, string errorMessage) AddTicketWithError(ticket newTicket)
        {
            for (int attempt = 0; attempt < 3; attempt++)
            {
                using (var transaction = context.Database.BeginTransaction())
                {
                    try
                {
                    if (newTicket.schedule_id == Guid.Empty)
                        return (false, "Schedule ID is required");

                    if (string.IsNullOrEmpty(newTicket.seat_label))
                        return (false, "Seat label is required");

                    if (newTicket.price <= 0)
                        return (false, "Price must be greater than 0");

                    context.ChangeTracker.DetectChanges();

                    var existingPaidSeat = context.tickets
                        .FirstOrDefault(t => t.schedule_id == newTicket.schedule_id &&
                                       t.seat_label == newTicket.seat_label &&
                                       t.ispaid == true);

                    if (existingPaidSeat != null)
                    {
                        transaction.Rollback();
                        return (false, "Ghế này đã được đặt. Vui lòng chọn ghế khác.");
                    }

                    var existingUnpaidSeats = context.tickets
                        .Where(t => t.schedule_id == newTicket.schedule_id &&
                                   t.seat_label == newTicket.seat_label &&
                                   t.ispaid == false)
                        .ToList();

                    if (existingUnpaidSeats.Any())
                    {
                        foreach (var unpaidTicket in existingUnpaidSeats)
                        {
                            context.tickets.Remove(unpaidTicket);
                        }
                        context.SaveChanges();
                    }

                    newTicket.ticket_id = GenerateTicketId();
                    newTicket.created_at = DateTime.Now;
                    newTicket.updated_at = DateTime.Now;

                    if (!string.IsNullOrEmpty(newTicket.staff_id) && newTicket.staff_id.Length > 8)
                    {
                        newTicket.staff_id = newTicket.staff_id.Substring(0, 8);
                    }

                    context.tickets.Add(newTicket);
                    context.SaveChanges();

                    transaction.Commit();
                    return (true, null);
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();

                        bool canRetry = false;
                        var innerEx = ex;
                        while (innerEx != null)
                        {
                            if (innerEx is System.Data.SqlClient.SqlException sqlEx)
                            {
                                if (sqlEx.Number == 2627 || sqlEx.Number == 2601)
                                {
                                    canRetry = true;
                                    break;
                                }
                            }
                            innerEx = innerEx.InnerException;
                        }

                        if (attempt == 2 || !canRetry)
                        {
                            var errorMsg = "Database error occurred";
                            innerEx = ex;
                            while (innerEx != null)
                            {
                                if (innerEx is System.Data.SqlClient.SqlException sqlEx)
                                {
                                    errorMsg = $"SQL Error {sqlEx.Number}: {sqlEx.Message}";
                                    break;
                                }
                                innerEx = innerEx.InnerException;
                            }
                            return (false, errorMsg);
                        }

                        System.Threading.Thread.Sleep(100);
                    }
                }
            }

            return (false, "Failed after multiple attempts");
        }

        public bool UpdateTicketPaymentStatus(string ticketId, bool isPaid)
        {
            try
            {
                var ticket = context.tickets.FirstOrDefault(t => t.ticket_id == ticketId);
                if (ticket == null) return false;

                ticket.ispaid = isPaid;
                ticket.updated_at = DateTime.Now;

                context.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool DeleteTicket(string ticketId)
        {
            try
            {
                var ticket = context.tickets.FirstOrDefault(t => t.ticket_id == ticketId);
                if (ticket == null) return false;

                context.tickets.Remove(ticket);
                context.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public void CleanupUnpaidTickets(Guid scheduleId, string seatLabel)
        {
            try
            {
                var unpaidTickets = context.tickets
                    .Where(t => t.schedule_id == scheduleId &&
                               t.seat_label == seatLabel &&
                               t.ispaid == false)
                    .ToList();

                if (unpaidTickets.Any())
                {
                    foreach (var ticket in unpaidTickets)
                    {
                        context.tickets.Remove(ticket);
                    }
                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error cleaning up unpaid tickets: {ex.Message}");
            }
        }

        private string GenerateTicketId()
        {
            string ticketId;
            int counter = 0;

            do
            {
                var timestamp = DateTime.Now.ToString("yyyyMMddHHmmss");
                var milliseconds = DateTime.Now.Millisecond.ToString("000");

                var baseId = $"{timestamp.Substring(2)}{counter:00}";
                ticketId = baseId.Substring(0, Math.Min(12, baseId.Length));

                counter++;

                if (counter > 99)
                {
                    ticketId = Guid.NewGuid().ToString("N").Substring(0, 12);
                    break;
                }
            }
            while (context.tickets.Any(t => t.ticket_id == ticketId));

            return ticketId;
        }

        public List<room_sections> GetRoomSections(Guid roomId)
        {
            return context.room_sections
                .Where(rs => rs.room_id == roomId)
                .OrderBy(rs => rs.section_name)
                .ToList();
        }

        public List<string> GetTicketTypes()
        {
            return new List<string> { "Trẻ em", "Học sinh", "Người lớn" };
        }

        public int GetTicketTypeId(int index)
        {
            return index;
        }

        public List<string> GetPaymentMethods()
        {
            return new List<string> { "Tiền mặt", "PayOS" };
        }

        public int GetPaymentMethodId(int index)
        {
            return index;
        }

        public List<SeatInfo> GenerateSeatLayoutBySections(Guid roomId)
        {
            var seatInfos = new List<SeatInfo>();
            var sections = GetRoomSections(roomId);

            if (!sections.Any())
            {

                var room = context.rooms.FirstOrDefault(r => r.room_id == roomId);
                if (room != null)
                {
                    for (int i = 1; i <= room.capacity; i++)
                    {
                        string seatLabel = ConvertGlobalNumberToSeatLabel(i);

                        seatInfos.Add(new SeatInfo
                        {
                            SeatNumber = i.ToString(),
                            IsVip = false,
                            SectionName = "Main Hall",
                            GlobalSeatNumber = i.ToString(),
                            SeatLabel = seatLabel
                        });
                    }
                }
                return seatInfos;
            }

            int globalSeatNumber = 1;
            foreach (var section in sections.OrderBy(s => s.section_name))
            {
                int totalSeatsInSection = section.num_rows * section.seat_per_row;
                int sectionSeatNumber = 1;

                for (int i = 0; i < totalSeatsInSection; i++)
                {
                    // Calculate row (1-based to match AddRoomForm logic)
                    int row = (i / section.seat_per_row) + 1;
                    bool isVip = false;

                    // VIP logic matching AddRoomForm exactly
                    if (section.row_num_vip.HasValue && section.start_row_num_vip.HasValue)
                    {
                        bool isVipCondition = (section.row_num_vip ?? 0) > 0 &&
                                            row >= (section.start_row_num_vip ?? 1) &&
                                            row < (section.start_row_num_vip ?? 1) + (section.row_num_vip ?? 0) &&
                                            (section.start_row_num_vip ?? 1) + (section.row_num_vip ?? 0) <= section.num_rows;

                        isVip = isVipCondition;
                    }

                    // Convert global seat number to seat label
                    string seatLabel = ConvertGlobalNumberToSeatLabel(globalSeatNumber);

                    seatInfos.Add(new SeatInfo
                    {
                        SeatNumber = sectionSeatNumber.ToString(),
                        IsVip = isVip,
                        SectionName = section.section_name,
                        Row = row,
                        SeatInRow = (i % section.seat_per_row) + 1,
                        GlobalSeatNumber = globalSeatNumber.ToString(),
                        SeatLabel = seatLabel
                    });

                    sectionSeatNumber++;
                    globalSeatNumber++;
                }
            }

            return seatInfos;
        }


        public bool IsSeatVipByRoom(string seatNumber, Guid roomId)
        {
            var seatInfos = GenerateSeatLayoutBySections(roomId);
            var seatInfo = seatInfos.FirstOrDefault(s => s.SeatNumber == seatNumber);
            return seatInfo?.IsVip ?? false;
        }
    }
}

