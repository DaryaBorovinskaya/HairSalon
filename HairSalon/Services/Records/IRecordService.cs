using HairSalon.Controllers.DTO;
using HairSalon.Models;
using HairSalon.Stores;

namespace HairSalon.Services.Records
{
    public interface IRecordService
    {
        public void Add(RecordPostDTO recordPostDTO);

        public List<Record> GetAll();

        public List<Record> GetByData(DateTime date);


        public void Update(string id, RecordPostDTO recordPostDTO);

        public void Delete(string id);
    }
}
