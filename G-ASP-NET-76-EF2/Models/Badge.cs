using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace G_ASP_NET_76_EF2.Models
{
    public class Badge
    {
        public int id { get; set; }
        public int CredentialNumber { get; set; }
        public DateTime IssueDate { get; set; }
        public int TierEnum { get; set; }
        public int AttendeeId { get; set; }
        public Attendee Attendee { get; set; }

    }
}
