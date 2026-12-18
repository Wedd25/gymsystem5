namespace gymsystem.Entities
{
    public class Session:BaseEntity
    {
        public string Describtion { get; set; } = default!;
        public int Capacity { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }


        #region RelationShips
        public int TrainerId { get; set; }
        public Trainer Trainer { get; set; } = default!;
        #endregion
    }
}
