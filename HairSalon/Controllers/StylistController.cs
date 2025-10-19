using HairSalon.Controllers.DTO;
using HairSalon.Models;
using HairSalon.Services.Stylists;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace HairSalon.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StylistController : ControllerBase
    {
        private readonly IStylistService _service;

        public StylistController(IStylistService service)
        {
            _service = service;
        }

        [HttpPost]
        public IActionResult Add([FromBody] StylistPostDTO stylistPostDTO)
        {
            try
            {
                _service.Add(stylistPostDTO);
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
                                    [FromBody] StylistPostDTO stylistPostDTO)
        {
            try
            {
                _service.Update(id, stylistPostDTO);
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
