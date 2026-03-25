namespace BdApp.Models
{
    public class Etudiant
    {
        public int ID { get; set; }
        public string Matricule { get; set; }
        public string Nom { get; set; }
        public string Postnom { get; set; }
        public string Prenom { get; set; }
        public string Sexe { get; set; }
        public DateTime DateNaiss { get; set; }
        public string LieuNaiss { get; set; }
        public int PromotionID { get; set; }
        public virtual Promotion Promotion { get; set; }
    }
}
