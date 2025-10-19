using HairSalon.Controllers.DTO;
using HairSalon.Models;
using HairSalon.Stores;

namespace HairSalon.Services.Hairdressings
{
    public interface IHairdressingService
    {
        public void Add(HairdressingPostDTO hairdressingPostDTO);
        public List<Hairdressing> GetAll();
        public void Update(string id, HairdressingPostDTO hairdressing);
        public void Delete(string id);
    }
}
