namespace HairSalon.Models
{
    /// <summary>
    /// Парикмахер
    /// </summary>
    public class Stylist  
    {
        public string Id { get; set; } = Guid.NewGuid().ToString(); // Автогенерация ID
        public string Surname { get ; set ; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;

        public uint MaxCountOfRecords = 0;
    }
}
