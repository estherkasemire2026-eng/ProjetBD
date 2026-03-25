namespace BdApp.Models
{
    public class Promotion
    {
        public int ID { get; set; }
        public string Code { get; set; }
        public string Libelle { get; set; }
        public virtual List<Etudiant> Etudiants { get; set; }
    }
}
