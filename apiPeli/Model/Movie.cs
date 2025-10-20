using Azure.Messaging;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace apiPeli.Model
{
    //[Table(Schema = "movie")]
    public class Movie
    {
        public int Id {  get; set; }

        public string code { get; set; }

        [StringLength(40, MinimumLength = 3, ErrorMessage = "la longitud del titulo no puede ser < 3 o > a 40")]
        [Required (ErrorMessage ="El titulo es obligatorio")]
        public string name { get; set; } = null!;


        [StringLength(40, MinimumLength =3, ErrorMessage = "la longitud del autor no puede ser < 3 o > a 40")]
        [Required(ErrorMessage = "El autor es obligatorio")]
        public string author { get; set; } = null!;

        [Required(ErrorMessage ="el productos es obligatorio")]
        public string productora { get; set; }

        [Required(ErrorMessage ="La fecha es obligatoria")]
        public DateTime datePublication { get; set; }


        public DateTime dateAddTvBox { get; set; } = DateTime.Now;


        [Range(0.01, (double)decimal.MaxValue, ErrorMessage ="El presio debe ser un valor positivo")]
        [Column(TypeName ="decimal(18,2)")]
        public decimal price { get; set; }

        public bool state { get; set; } = true;

        [Required(ErrorMessage = "El genero es obligatorio")]

        public string gene { get; set; } = null!;


    }
}
