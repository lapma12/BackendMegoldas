using Martin_Lapostyán_backend.Models;
using Martin_Lapostyán_backend.Models.DTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Martin_Lapostyán_backend.Controllers
{
    [Route("api/Jegy")]
    [ApiController]
    public class JegyController : ControllerBase
    {
        private readonly OsztalynaploContext context;

        public JegyController(OsztalynaploContext context)
        {
            this.context = context;
        }
        public const string USERID = "FKB3F4FEA09CE43C";

        [HttpGet("feladat12")]
        public ActionResult GetCountJegy()
        {
            try
            {
                var jegycount = context.Jegyeks.Count();
                if (jegycount > 0) 
                {
                    return Ok($"összes jegy száma: {jegycount}");
                }
                return StatusCode(400, new { value = "Hiba" });
            }
            catch(Exception ex)
            {
                return StatusCode(400, new { ex.Message });
            }
        }

        [HttpPost("feladat13")]
        public ActionResult AddNewJegy(string userid,[FromBody] AddJegyDto addJegyDto)
        {
            try
            {
                if(userid != USERID)
                {
                    return StatusCode(401, "Nincs jogosultsága új versenyző felvételéhez!");
                }
                var jegy = new Jegyek
                {
                    JegySzammal = addJegyDto.JegySzammal,
                    JegySzoveggel = addJegyDto.JegySzoveggel,
                    BeirasDatuma = addJegyDto.BeirasDatuma,
                    ModositasDatuma = addJegyDto.ModositasDatuma,
                    IdTanarok = addJegyDto.IdTanarok,
                    IdTantargyak = addJegyDto.IdTantargyak
                };

                if(jegy != null)
                {
                    context.Jegyeks.Add(jegy);
                    context.SaveChanges();
                    return StatusCode(201, "Jegy hozzáadása sikeresen megtörtént");
                }
                return StatusCode(400, new { message = "Hiba" });
            }
            catch (Exception ex)
            {
                return StatusCode(400, new { ex.Message });
            }
        }

        [HttpPut("{id}")]
        public ActionResult UpdateJegy(string userid, int id, [FromBody] AddJegyDto updateJegyDto)
        {
            try
            {
                
                if (userid != USERID)
                {
                    return StatusCode(401, "Nincs jogosultsága a jegy módosításához!");
                }

                
                var jegy = context.Jegyeks.FirstOrDefault(j => j.Id == id); 

                if (jegy == null)
                {
                    return StatusCode(404, "A keresett jegy nem található!");
                }

                // Adatok frissítése
                jegy.JegySzammal = updateJegyDto.JegySzammal;
                jegy.JegySzoveggel = updateJegyDto.JegySzoveggel;
                jegy.BeirasDatuma = updateJegyDto.BeirasDatuma; 
                jegy.ModositasDatuma = DateTime.Now; 
                jegy.IdTanarok = updateJegyDto.IdTanarok;
                jegy.IdTantargyak = updateJegyDto.IdTantargyak;

                context.SaveChanges();
                return StatusCode(200, "Jegy módosítása sikeresen megtörtént.");
            }
            catch (Exception ex)
            {
                return StatusCode(400, new { ex.Message });
            }
        }
        [HttpDelete("{id}")]
        public ActionResult DeleteJegy(int id)
        {
            try
            {
                var jegy = context.Jegyeks.FirstOrDefault(j => j.Id == id);

                if (jegy == null)
                {
                    return StatusCode(404, "A törölni kívánt jegy nem található!");
                }

                context.Jegyeks.Remove(jegy);
                context.SaveChanges();

                return StatusCode(200, "Jegy sikeresen törölve.");
            }
            catch (Exception ex)
            {
                return StatusCode(400, new { ex.Message });
            }
        }
    }
}
