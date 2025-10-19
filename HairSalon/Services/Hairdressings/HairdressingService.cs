using HairSalon.Controllers.DTO;
using HairSalon.Models;
using HairSalon.Stores;

namespace HairSalon.Services.Hairdressings
{
    public class HairdressingService : IHairdressingService
    {
        private void ValidateData(string name, decimal price, int duration)
        {
            if (name != string.Empty)
            {
                if (name.Length > 100) throw new Exception($"Длина {name} превышает 100");
            }

            if (price < 0) throw new Exception($"Значение {price} меньше нуля");
            if (duration < 0) throw new Exception($"Значение {duration} меньше нуля");
        }

        public void Add(HairdressingPostDTO hairdressingPostDTO)
        {
            ValidateData(hairdressingPostDTO.Name, hairdressingPostDTO.Price, hairdressingPostDTO.Duration);

            Hairdressing hairdressing = new Hairdressing()
            {
                Name = hairdressingPostDTO.Name,
                Price = hairdressingPostDTO.Price,
                Duration = hairdressingPostDTO.Duration
            };

            HairdressingStore.Instance.Add(hairdressing);
        }

        public List<Hairdressing> GetAll()
        {
            return HairdressingStore.Instance;
        }

        public void Update(string id, HairdressingPostDTO hairdressingPostDTO)
        {
            Hairdressing? findHairdressing = HairdressingStore.Instance.FirstOrDefault(h => h.Id == id);

            if (findHairdressing != null)
            {
                ValidateData(hairdressingPostDTO.Name, hairdressingPostDTO.Price, hairdressingPostDTO.Duration);

                findHairdressing.Name = hairdressingPostDTO.Name != string.Empty ? hairdressingPostDTO.Name : findHairdressing.Name;
                findHairdressing.Price = hairdressingPostDTO.Price != 0 ? hairdressingPostDTO.Price : findHairdressing.Price;
                findHairdressing.Duration = hairdressingPostDTO.Duration != 0 ? hairdressingPostDTO.Duration : findHairdressing.Duration;
            }
            else throw new Exception($"Элемент с id={id} не найден");
        }

        public void Delete(string id)
        {
            Hairdressing? findHairdressing = HairdressingStore.Instance.FirstOrDefault(h => h.Id == id);
            if (findHairdressing != null)
            {
                HairdressingStore.Instance.Remove(findHairdressing);
            }
            else throw new Exception($"Элемент с id={id} не найден");
        }
    }
}
