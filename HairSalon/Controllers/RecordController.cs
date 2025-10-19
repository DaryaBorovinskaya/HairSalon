using HairSalon.Controllers.DTO;
using HairSalon.Models;
using HairSalon.Services.Records;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace HairSalon.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RecordController : ControllerBase
    {
        private readonly IRecordService _service;

        public RecordController(IRecordService service)
        {
            _service = service;
        }


        [HttpPost]
        public IActionResult Add([FromBody] RecordPostDTO recordPostDTO)
        {
            try
            {
                _service.Add(recordPostDTO);
                return StatusCode(201);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            try
            {
                return Ok(_service.GetAll());
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("{date}")]
        public IActionResult GetByData([FromQuery] DateTime date)
        {
            try
            {
                return Ok(_service.GetByData(date));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPatch]
        public IActionResult Update([FromQuery] string id, 
                                    [FromBody] RecordPostDTO recordPostDTO)
        {
            try
            {
                _service.Update(id, recordPostDTO);
                return Ok();
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }


        [HttpDelete]
        public IActionResult Delete([FromQuery] string id)
        {
            try
            {
                _service.Delete(id);
                return Ok();
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
    }
}
