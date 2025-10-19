using HairSalon.Controllers.DTO;
using HairSalon.Models;
using HairSalon.Services.Hairdressings;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace HairSalon.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HairdressingController : ControllerBase
    {
        private readonly IHairdressingService _service;

        public HairdressingController(IHairdressingService service)
        {
            _service = service;
        }

        [HttpPost]
        public IActionResult Add([FromBody] HairdressingPostDTO hairdressingPostDTO)
        {
            try
            {
                _service.Add(hairdressingPostDTO);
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


        [HttpPatch]
        public IActionResult Update([FromQuery] string id, 
                                    [FromBody] HairdressingPostDTO hairdressingPostDTO)
        {
            try
            {
                _service.Update(id, hairdressingPostDTO);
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
