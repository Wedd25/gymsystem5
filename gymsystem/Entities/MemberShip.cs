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

    }
}
