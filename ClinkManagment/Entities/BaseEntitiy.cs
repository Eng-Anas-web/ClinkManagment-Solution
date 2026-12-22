namespace ClinkManagment.Entities
{
    public abstract class BaseEntitiy
    {
        public int Id { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;


    }
}
