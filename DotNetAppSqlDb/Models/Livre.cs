using System;
using System.ComponentModel.DataAnnotations;

namespace DotNetAppSqlDb.Models
{
    public class Livre
    {
        public int ID { get; set; }
        public string Titre { get; set; }
        public string Auteur { get; set; }
        public string Genre { get; set; }
        [Display(Name = "Année de publication")]
        public int AnneePublication { get; set; }
        public bool Disponible { get; set; }
    }
}