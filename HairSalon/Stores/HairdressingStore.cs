using HairSalon.Models;

namespace HairSalon.Stores
{
    public class HairdressingStore
    {
        private static List<Hairdressing> _hairdressings;

        public static List<Hairdressing> Instance
        {
            get
            {
                if (_hairdressings == null)
                    _hairdressings = new List<Hairdressing>();
                return _hairdressings;
            }
        }
    }
}
