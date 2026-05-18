namespace Martin_Lapostyán_backend.Models.DTOs
{
    public class AddJegyDto
    {

        public int? JegySzammal { get; set; }

        public string? JegySzoveggel { get; set; }

        public DateTime? BeirasDatuma { get; set; }

        public DateTime? ModositasDatuma { get; set; }

        public int? IdTanarok { get; set; }

        public int? IdTantargyak { get; set; }
    }
}
