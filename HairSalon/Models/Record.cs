namespace HairSalon.Models
{
    /// <summary>
    /// Запись
    /// </summary>
    public class Record
    {
        public string Id { get; set; } = Guid.NewGuid().ToString(); // Автогенерация ID
        public string StylistID { get; set; } = string.Empty;
        public string HairdressingID { get; set; } = string.Empty;

        public string ClientName { get; set; } = string.Empty;
        public string ClientPhoneNumber { get; set; } = string.Empty;

        public DateTime DateOfRecord { get; set; } = DateTime.MinValue;
        public DateTime StartTime { get; set; } = DateTime.MinValue;


    }
}
