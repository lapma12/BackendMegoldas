using Martin_Lapostyán_backend.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Martin_Lapostyán_backend.Controllers
{
    [Route("api/Tantargy")]
    [ApiController]
    public class TantargyController : ControllerBase
    {
        private readonly OsztalynaploContext context;

        public TantargyController(OsztalynaploContext context)
        {
            this.context = context;
        }

        [HttpGet("feladat9")]
        public ActionResult GetAllSubject()
        {
            try
            {
                var alldata = context.Tantargyaks.ToList();
                return Ok(alldata);
            }
            catch(Exception ex)
            {
                return StatusCode(400, new { ex.Message });
            }
        }

        [HttpGet("feladat10")]
        public ActionResult GetSubjectWithJegy(string sub) 
        {
            try
            {
                var keres = context.Tantargyaks.Where(x => x.TantargyNev == sub).Select(s => new
                {
                    s.Id,
                    s.TantargyNev,
                    s.TantargyLeiras,
                    jegyeks = s.Jegyeks.Select(j => new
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
                if(keres != null)
                {
                   return Ok(keres);
                }
                return NotFound();
            }
            catch(Exception ex)
            {
                return StatusCode(400, new { ex.Message });
            }
        }
    }
}
