using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations.Schema;

namespace gymsystem.Entities
{
    public class MemberShip : BaseEntity
    {
        public int PlanId { get; set; }
        public Plan Plan { get; set; } = default!;

        public int MemberId { get; set; }
        public Member member { get; set; } = default!;

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        [NotMapped]
        public String Status => StartDate > DateTime.UtcNow ? "Upcoming" : EndDate > DateTime.UtcNow ? "Active" : "Expired";
             

    }
}
