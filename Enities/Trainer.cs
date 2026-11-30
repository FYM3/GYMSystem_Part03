using GYMSystem_Part03.Entites.Enums;

namespace GYMSystem_Part03.Entites
{
    public class Trainer : GymUser
    {
        public Specailities Specailty { get; set; }
        public ICollection<Session> Sessions { get; set; } = default!;
    }
}
