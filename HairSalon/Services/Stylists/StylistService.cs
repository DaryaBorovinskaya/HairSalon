using HairSalon.Controllers.DTO;
using HairSalon.Models;
using HairSalon.Stores;
using System.Xml.Linq;

namespace HairSalon.Services.Stylists
{
    public class StylistService : IStylistService
    {
        private void ValidateData(string surname, string name, string phoneNumber)
        {
            if (surname != string.Empty )
            {
                if (surname.Length > 100) throw new Exception($"Длина {surname} превышает 100");
            }

            if (name != string.Empty)
            {
                if (name.Length > 100) throw new Exception($"Длина {name} превышает 100");
            }

            if (phoneNumber != string.Empty)
            {
                if (phoneNumber.Length > 100) throw new Exception($"Длина {phoneNumber} превышает 100");
                
                foreach(char symb in phoneNumber)
                {
                    if (!char.IsDigit(symb))
                        throw new Exception($"Номер телефона {phoneNumber} содержит символ(ы), не явл. числом");
                    

                }
                
            }
        }

        public void Add(StylistPostDTO stylistPostDTO)
        {
            ValidateData(stylistPostDTO.Surname, stylistPostDTO.Name, stylistPostDTO.PhoneNumber);

            Stylist stylist = new Stylist()
            {
                Surname = stylistPostDTO.Surname,
                Name = stylistPostDTO.Name,
                PhoneNumber = stylistPostDTO.PhoneNumber
            };

            StylistStore.Instance.Add(stylist);
        }

        public List<Stylist> GetAll()
        {
            return StylistStore.Instance;
        }

        public void Update(string id, StylistPostDTO stylistPostDTO)
        {
            Stylist? findStylist = StylistStore.Instance.FirstOrDefault(h => h.Id == id);

            if (findStylist != null)
            {
                ValidateData(stylistPostDTO.Surname, stylistPostDTO.Name, stylistPostDTO.PhoneNumber);


                findStylist.Surname = stylistPostDTO.Surname != string.Empty ? stylistPostDTO.Surname : findStylist.Surname;
                findStylist.Name = stylistPostDTO.Name != string.Empty ? stylistPostDTO.Name : findStylist.Name;
                findStylist.PhoneNumber = stylistPostDTO.PhoneNumber != string.Empty ? stylistPostDTO.PhoneNumber : findStylist.PhoneNumber;
            }
            else throw new Exception($"Элемент с id={id} не найден");
        }

        public void Delete(string id)
        {
            Stylist? findStylist = StylistStore.Instance.FirstOrDefault(h => h.Id == id);
            if (findStylist != null)
            {
                StylistStore.Instance.Remove(findStylist);
            }
            else throw new Exception($"Элемент с id={id} не найден");
        }
    }
}
