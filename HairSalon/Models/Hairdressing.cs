namespace HairSalon.Models
{
    /// <summary>
    /// Парикмахерская услуга
    /// </summary>
    public class Hairdressing
    {
        public string Id { get; set; } = Guid.NewGuid().ToString(); // Автогенерация ID
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; } = 0;

        /// <summary>
        /// Продолжительность услуги (в минутах)
        /// </summary>
        public int Duration { get; set; } = 0;
    }
}
