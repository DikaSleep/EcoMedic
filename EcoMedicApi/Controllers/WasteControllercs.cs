using EcoMedicApi.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using EcoMedicApi.Models;

namespace EcoMedicApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WasteControllercs : ControllerBase
    {
        private readonly EcoContext dbc;
        public WasteControllercs(EcoContext context)
        {
            dbc = context;
        }

        [HttpGet("waste")]
        public async Task<IActionResult> GetWaste()
        {
            var waste = await dbc.WasteRecords.Select(w => new
            {
                w.UserId,
                w.CategoryId,
                w.WasteName,
                w.Weight
            }).ToListAsync();

            return Ok(waste);
        }

        [HttpPost("Create")]
        [Authorize]
        public async Task<IActionResult> CreateWaste(create result)
        {
            var userId = Convert.ToInt32(User.FindFirstValue("userId"));


            dbc.WasteRecords.Add(new WasteRecord
            {
                UserId = userId,
                WasteName = result.WasteName,
                Weight = result.Weight
            });

            await dbc.SaveChangesAsync();

            return Ok(new
            {
                message = "Create Succesfull"
            });
        }



            public class create
        {
            [Required] public string WasteName { get; set; }
            [Required] public decimal Weight { get; set; }
        }
    }
}
