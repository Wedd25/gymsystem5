using gymsystem.Entities;

namespace gymsystem.Entities
{
    public class Member : GymUser
    {
        public string? photo { get; set; }

        public ICollection<MemberShip> MembersSubscriptions { get; set; } = new HashSet<MemberShip>();
    }
}