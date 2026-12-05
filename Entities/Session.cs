namespace GymManagmentSystem.Entities
{
    public class Session : BaseEntity<int>
    {
        public string Description { get; set; }
        public int Capacity { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public int TrainerId { get; set; } //fk
        public Trainer trainer { get; set; }

        

    }
}
