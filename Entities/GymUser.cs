using GymManagmentSystem.Entities.Enums;

namespace GymManagmentSystem.Entities
{
    public class GymUser : BaseEntity<int>
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public DateTime DateOfBirth { get; set; }
        public Gender Gender { get; set; }
        public Address Address { get; set; }
    }
}
