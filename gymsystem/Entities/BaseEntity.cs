namespace gymsystem.Entities
{
    public abstract class BaseEntity
    {
        public int Id { get; set; }
        public DateTime? CreateedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }


    }
}
