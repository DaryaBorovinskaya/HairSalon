namespace HairSalon.Controllers.DTO
{
    public class RecordPostDTO
    {
        public string StylistID { get; set; }
        public string HairdressingID { get; set; }

        public string ClientName { get; set; }
        public string ClientPhoneNumber { get; set; }

        public DateTime DateOfRecord { get; set; } = DateTime.MinValue;
        public DateTime StartTime { get; set; } = DateTime.MinValue;

    }
}
