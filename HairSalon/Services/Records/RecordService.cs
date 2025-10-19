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
                    DateOfRecord = recordPostDTO.DateOfRecord,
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
            return RecordStore.Instance.Where(r=> r.DateOfRecord == date).ToList();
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


        public void Update(Record record)
        {
            Record? findRecord = RecordStore.Instance.FirstOrDefault(h => h.Id == record.Id);

            if (findRecord != null)
            {
                ValidateData(record.ClientName, record.ClientPhoneNumber);

                findRecord.StylistID = CheckingStylistID(record.StylistID) ? record.StylistID : findRecord.StylistID;
                findRecord.HairdressingID = CheckingHairdressingID(record.HairdressingID) ? record.HairdressingID : findRecord.HairdressingID;

                findRecord.ClientName = record.ClientName != string.Empty ? record.ClientName : findRecord.ClientName;
                findRecord.ClientPhoneNumber = record.ClientPhoneNumber != string.Empty ? record.ClientPhoneNumber : findRecord.ClientPhoneNumber;

                findRecord.DateOfRecord = record.DateOfRecord != DateTime.MinValue ? record.DateOfRecord : findRecord.DateOfRecord;
                findRecord.StartTime = record.StartTime != DateTime.MinValue ? record.StartTime : findRecord.StartTime;

            }
            else throw new Exception($"Элемент с id={record.Id} не найден");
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
