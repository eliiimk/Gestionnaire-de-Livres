namespace GestionnaireLivresWPF.Models
{
    /// <summary>
    /// Modèle représentant un livre
    /// </summary>
    public class Livre
    {
        /// <summary>
        /// Identifiant unique du livre
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Titre du livre
        /// </summary>
        public string Titre { get; set; } = string.Empty;

        /// <summary>
        /// Auteur du livre
        /// </summary>
        public string Auteur { get; set; } = string.Empty;

        /// <summary>
        /// Année de publication
        /// </summary>
        public int Annee { get; set; }

        /// <summary>
        /// Genre du livre
        /// </summary>
        public string Genre { get; set; } = string.Empty;

        /// <summary>
        /// Indique si le livre a été lu
        /// </summary>
        public bool Lu { get; set; }

        public override string ToString()
        {
            string statutLu = Lu ? "[Lu]" : "[Non lu]";
            return $"{Titre} - {Auteur} ({Annee}) [{Genre}] {statutLu}";
        }
    }
}
