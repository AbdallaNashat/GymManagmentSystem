using GymManagmentSystem.Entities.Enums;

namespace GymManagmentSystem.Entities
{
    public class Member : GymUser
    {
        // CreatedAt --> JoinDate
        public string? Photo { get; set; }

        public ICollection<MemberShip> Plans { get; set; }

    }
}
