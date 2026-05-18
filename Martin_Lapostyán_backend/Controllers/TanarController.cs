using Martin_Lapostyán_backend.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Martin_Lapostyán_backend.Controllers
{
    [Route("api/Tanar")]
    [ApiController]
    public class TanarController : ControllerBase
    {
        private readonly OsztalynaploContext context;

        public TanarController(OsztalynaploContext context)
        {
            this.context = context;
        }
        [HttpGet("feladat11")]
        public ActionResult GetAllTeacherData()
        {
            try
            {
                var tanarok = context.Tanaroks.Select(t => new
                {
                    t.Id,
                    t.VezetekNev,
                    t.KeresztNev,
                    t.Email,
                    t.Nem,
                    jegyeks = t.Jegyeks.Select(j => new
                    {
                        j.Id,
                        j.JegySzammal,
                        j.JegySzoveggel,
                        j.BeirasDatuma,
                        j.ModositasDatuma,
                        j.IdTanarok,
                        j.IdTantargyak

                    }).ToList()
                }).ToList();
                return Ok(tanarok);
            }
            catch(Exception ex)
            {
                return StatusCode(400, new { ex.Message } );
            }
        }
    }
}
