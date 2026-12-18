namespace gymsystem.Entities
{
    public class Plan :BaseEntity
    {
        public string Name { get; set; } = default!;
        public string Describtion { get; set; } = default!;
        public int DurationDays { get; set; }
        public decimal Price { get; set; }
        public bool IsActive { get; set; }


        #region RelationShip
        public ICollection<MemberShip> PlanSubscription { get; set; } = new HashSet<MemberShip>();
        #endregion

    }
}
