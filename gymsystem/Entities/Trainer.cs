using gymsystem.Entities.Enum;

namespace gymsystem.Entities
{
    public class Trainer :GymUser
    {
        public DateTime HireDate { get; set; }
        public Specialties Specialties { get; set; }

        #region RelationShips
        public ICollection<Session> TrainerSessions { get; set; } = new HashSet<Session>();
        #endregion
    }
}
