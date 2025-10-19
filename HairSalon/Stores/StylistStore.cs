using HairSalon.Models;

namespace HairSalon.Stores
{
    public class StylistStore
    {
        private static List<Stylist> _stylists;

        public static List<Stylist> Instance
        {
            get
            {
                if (_stylists == null)
                    _stylists = new List<Stylist>();
                return _stylists;
            }
        }
    }
}
