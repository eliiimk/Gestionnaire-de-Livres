using System.Data.SQLite;
using GestionnaireLivresWPF.Models;

namespace GestionnaireLivresWPF.Data
{
    /// <summary>
    /// Dépôt SQLite pour gérer les opérations CRUD sur les livres
    /// </summary>
    public class LivreRepository
    {
        private const string DatabasePath = "livres.db";
        private readonly string _connectionString;

        public LivreRepository()
        {
            _connectionString = $"Data Source={DatabasePath};Version=3;";
            InitializeDatabase();
        }

        /// <summary>
        /// Initialise la base de données en créant la table si elle n'existe pas
        /// </summary>
        private void InitializeDatabase()
        {
            using (var connection = new SQLiteConnection(_connectionString))
            {
                connection.Open();
                string createTableQuery = @"
                    CREATE TABLE IF NOT EXISTS livres (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Titre TEXT NOT NULL,
                        Auteur TEXT NOT NULL,
                        Annee INTEGER NOT NULL,
                        Genre TEXT NOT NULL,
                        Lu INTEGER NOT NULL DEFAULT 0
                    );";

                using (var command = new SQLiteCommand(createTableQuery, connection))
                {
                    command.ExecuteNonQuery();
                }
            }
        }

        /// <summary>
        /// Récupère tous les livres de la base de données
        /// </summary>
        public List<Livre> GetAllLivres()
        {
            var livres = new List<Livre>();

            using (var connection = new SQLiteConnection(_connectionString))
            {
                connection.Open();
                string query = "SELECT Id, Titre, Auteur, Annee, Genre, Lu FROM livres ORDER BY Titre;";

                using (var command = new SQLiteCommand(query, connection))
                {
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            livres.Add(new Livre
                            {
                                Id = (int)reader["Id"],
                                Titre = (string)reader["Titre"],
                                Auteur = (string)reader["Auteur"],
                                Annee = (int)reader["Annee"],
                                Genre = (string)reader["Genre"],
                                Lu = (int)reader["Lu"] == 1
                            });
                        }
                    }
                }
            }

            return livres;
        }

        /// <summary>
        /// Ajoute un nouveau livre à la base de données avec paramètres SQL
        /// </summary>
        public void AddLivre(Livre livre)
        {
            using (var connection = new SQLiteConnection(_connectionString))
            {
                connection.Open();
                string query = @"
                    INSERT INTO livres (Titre, Auteur, Annee, Genre, Lu)
                    VALUES (@Titre, @Auteur, @Annee, @Genre, @Lu);";

                using (var command = new SQLiteCommand(query, connection))
                {
                    // Utiliser des paramètres nommés pour éviter les injections SQL
                    command.Parameters.AddWithValue("@Titre", livre.Titre);
                    command.Parameters.AddWithValue("@Auteur", livre.Auteur);
                    command.Parameters.AddWithValue("@Annee", livre.Annee);
                    command.Parameters.AddWithValue("@Genre", livre.Genre);
                    command.Parameters.AddWithValue("@Lu", livre.Lu ? 1 : 0);

                    command.ExecuteNonQuery();
                }
            }
        }

        /// <summary>
        /// Met à jour un livre existant avec paramètres SQL
        /// </summary>
        public void UpdateLivre(Livre livre)
        {
            using (var connection = new SQLiteConnection(_connectionString))
            {
                connection.Open();
                string query = @"
                    UPDATE livres
                    SET Titre = @Titre, Auteur = @Auteur, Annee = @Annee, Genre = @Genre, Lu = @Lu
                    WHERE Id = @Id;";

                using (var command = new SQLiteCommand(query, connection))
                {
                    // Utiliser des paramètres nommés pour éviter les injections SQL
                    command.Parameters.AddWithValue("@Id", livre.Id);
                    command.Parameters.AddWithValue("@Titre", livre.Titre);
                    command.Parameters.AddWithValue("@Auteur", livre.Auteur);
                    command.Parameters.AddWithValue("@Annee", livre.Annee);
                    command.Parameters.AddWithValue("@Genre", livre.Genre);
                    command.Parameters.AddWithValue("@Lu", livre.Lu ? 1 : 0);

                    command.ExecuteNonQuery();
                }
            }
        }

        /// <summary>
        /// Supprime un livre de la base de données
        /// </summary>
        public void DeleteLivre(int id)
        {
            using (var connection = new SQLiteConnection(_connectionString))
            {
                connection.Open();
                string query = "DELETE FROM livres WHERE Id = @Id;";

                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Id", id);
                    command.ExecuteNonQuery();
                }
            }
        }

        /// <summary>
        /// Récupère le nombre total de livres
        /// </summary>
        public int GetTotalLivres()
        {
            using (var connection = new SQLiteConnection(_connectionString))
            {
                connection.Open();
                string query = "SELECT COUNT(*) FROM livres;";

                using (var command = new SQLiteCommand(query, connection))
                {
                    return (int)(long)command.ExecuteScalar();
                }
            }
        }

        /// <summary>
        /// Récupère le nombre de livres lus
        /// </summary>
        public int GetLivresLus()
        {
            using (var connection = new SQLiteConnection(_connectionString))
            {
                connection.Open();
                string query = "SELECT COUNT(*) FROM livres WHERE Lu = 1;";

                using (var command = new SQLiteCommand(query, connection))
                {
                    return (int)(long)command.ExecuteScalar();
                }
            }
        }
    }
}
