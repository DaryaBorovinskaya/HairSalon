using HairSalon.Models;

namespace HairSalon.Stores
{
    public class RecordStore
    {
        private static List<Record> _records;

        public static List<Record> Instance
        {
            get
            {
                if (_records == null)
                    _records = new List<Record>();
                return _records;
            }
        }
    }
}
