using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WF_CinemaSummer2025.OModels
{
    public class SeatInfo
    {
        public string SeatNumber { get; set; }
        public bool IsVip { get; set; }
        public string SectionName { get; set; }
        public int Row { get; set; }
        public int SeatInRow { get; set; }
        public string GlobalSeatNumber { get; set; }
        public string SeatLabel { get; set; }
    }
}
    