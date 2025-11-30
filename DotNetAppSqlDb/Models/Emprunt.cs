using System;
using System.ComponentModel.DataAnnotations;

namespace DotNetAppSqlDb.Models
{
    public class Emprunt
    {
        public int ID { get; set; }
        public int Id_Livre { get; set; }
        [Display(Name = "ID de l'utilisateur")]
        public int Id_Utilisateur { get; set; }
        [Display(Name = "Date à Rendre")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime DateLimite { get; set; }
    }

    public class EmpruntVue
    {
        public int ID;
        public string TitreLivre;
        public string PrenomUtilisateur;
        public string NomUtilisateur;
        public DateTime DateLimite;
    }
}