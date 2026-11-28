using EcoMedicApi.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EcoMedicApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class DoctorController : ControllerBase
    {
        private readonly EcoContext dbc;

        public DoctorController(EcoContext context)
        {
            dbc = context;
        }

        [HttpGet("doctors")]
        public async Task<IActionResult> GetDoctor()
        {
            var doctor =  await dbc.Doctors.Select(u => new
            {
                u.UserId,
                u.DisplayName,
                u.Specialty,
                u.Experience,
                u.Location
            }).ToListAsync();

            return Ok(new
            {
                message = "Get succes full",
                data = doctor
            });
        }
    }
}
