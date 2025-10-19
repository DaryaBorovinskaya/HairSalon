using HairSalon.Controllers.DTO;
using HairSalon.Models;
using HairSalon.Stores;

namespace HairSalon.Services.Stylists
{
    public interface IStylistService
    {
        public void Add(StylistPostDTO stylist);

        public List<Stylist> GetAll();

        public void Update(string id, StylistPostDTO stylist);

        public void Delete(string id);
    }
}
