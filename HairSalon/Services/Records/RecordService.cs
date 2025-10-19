using HairSalon.Controllers.DTO;
using HairSalon.Models;
using HairSalon.Stores;
using System.Diagnostics.Eventing.Reader;
using System.Xml.Linq;

namespace HairSalon.Services.Records
{
    public class RecordService : IRecordService
    {
        private void ValidateData(string clientName, string clientPhoneNumber)
        {
            if (clientName != string.Empty)
            {
                if (clientName.Length > 100) throw new Exception($"Длина {clientName} превышает 100");
            }


            if (clientPhoneNumber != string.Empty)
            {
                if (clientPhoneNumber.Length > 100) throw new Exception($"Длина {clientPhoneNumber} превышает 100");
                foreach (char symb in clientPhoneNumber)
                {
                    if (!char.IsDigit(symb))
                        throw new Exception($"Номер телефона {clientPhoneNumber} содержит символ(ы), не явл. числом");
                    
                }
                
            }
        }


        public void Add(RecordPostDTO recordPostDTO)
        {
            ValidateData(recordPostDTO.ClientName, recordPostDTO.ClientPhoneNumber);

            Hairdressing? findHairdressing;
            string? findStylistId;

            try
            {
                findHairdressing = HairdressingStore.Instance.FirstOrDefault(h => h.Id == recordPostDTO.HairdressingID);
                findStylistId = StylistStore.Instance.FirstOrDefault(s => s.Id == recordPostDTO.StylistID).Id;
            }
            catch(Exception)
            {
                throw new Exception($"Элемент с id={recordPostDTO.StylistID} не найден среди Stylist");
            }
            if (findHairdressing != null)
            { 
                Record record = new Record()
                {
                    HairdressingID = findHairdressing.Id,
                    StylistID = findStylistId,
                    ClientName = recordPostDTO.ClientName,
                    ClientPhoneNumber = recordPostDTO.ClientPhoneNumber,
                    StartTime = recordPostDTO.StartTime
                };

                RecordStore.Instance.Add(record);
            }

            else throw new Exception($"Элемент с id={recordPostDTO.HairdressingID} не найден среди Hairdressing");
        }

        public List<Record> GetAll()
        {
            return RecordStore.Instance;
        }

        public List<Record> GetByData(DateTime date)
        {
            return RecordStore.Instance.Where(r=> r.StartTime.Date == date.Date).ToList();
        }

        private bool CheckingStylistID(string stylistID)
        {
            Stylist? stylist = StylistStore.Instance.FirstOrDefault(h => h.Id == stylistID);
            if (stylist == null) return false;
            return true;
        }

        private bool CheckingHairdressingID(string hairdressingID)
        {
            Hairdressing? hairdressing = HairdressingStore.Instance.FirstOrDefault(h => h.Id == hairdressingID);
            if (hairdressing == null) return false;
            return true;
        }


        public void Update(string id, RecordPostDTO recordPostDTO)
        {
            Record? findRecord = RecordStore.Instance.FirstOrDefault(h => h.Id == id);

            if (findRecord != null)
            {
                ValidateData(recordPostDTO.ClientName, recordPostDTO.ClientPhoneNumber);

                findRecord.StylistID = CheckingStylistID(recordPostDTO.StylistID) ? recordPostDTO.StylistID : findRecord.StylistID;
                findRecord.HairdressingID = CheckingHairdressingID(recordPostDTO.HairdressingID) ? recordPostDTO.HairdressingID : findRecord.HairdressingID;

                findRecord.ClientName = recordPostDTO.ClientName != string.Empty ? recordPostDTO.ClientName : findRecord.ClientName;
                findRecord.ClientPhoneNumber = recordPostDTO.ClientPhoneNumber != string.Empty ? recordPostDTO.ClientPhoneNumber : findRecord.ClientPhoneNumber;

                findRecord.StartTime = recordPostDTO.StartTime != DateTime.MinValue ? recordPostDTO.StartTime : findRecord.StartTime;

            }
            else throw new Exception($"Элемент с id={id} не найден");
        }

        public void Delete(string id)
        {
            Record? findRecord = RecordStore.Instance.FirstOrDefault(h => h.Id == id);
            if (findRecord != null)
            {
                RecordStore.Instance.Remove(findRecord);
            }
            else throw new Exception($"Элемент с id={id} не найден");
        }
    }
}
