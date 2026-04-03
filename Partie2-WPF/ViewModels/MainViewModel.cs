using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using GestionnaireLivresWPF.Data;
using GestionnaireLivresWPF.Models;

namespace GestionnaireLivresWPF.ViewModels
{
    /// <summary>
    /// ViewModel principal pour la gestion des livres (MVVM)
    /// </summary>
    public class MainViewModel : BaseViewModel
    {
        private readonly LivreRepository _repository;
        private ObservableCollection<Livre> _livres;
        private ObservableCollection<Livre> _livresFiltres;
        private Livre? _livreSelectionne;
        private string _titre = string.Empty;
        private string _auteur = string.Empty;
        private string _annee = string.Empty;
        private string _genre = "Roman";
        private bool _lu;
        private string _recherche = string.Empty;
        private int _totalLivres;
        private int _livresLus;
        private double _pourcentageLus;

        public ICommand AjouterCommand { get; }
        public ICommand ModifierCommand { get; }
        public ICommand SupprimerCommand { get; }

        public MainViewModel()
        {
            _repository = new LivreRepository();
            _livres = new ObservableCollection<Livre>();
            _livresFiltres = new ObservableCollection<Livre>();

            AjouterCommand = new RelayCommand(_ => AjouterLivre());
            ModifierCommand = new RelayCommand(_ => ModifierLivre(), _ => LivreSelectionne != null);
            SupprimerCommand = new RelayCommand(_ => SupprimerLivre(), _ => LivreSelectionne != null);

            ChargerLivres();
        }

        // Propriétés publiques avec notification

        public ObservableCollection<Livre> LivresFiltres
        {
            get => _livresFiltres;
            set => SetProperty(ref _livresFiltres, value);
        }

        public Livre? LivreSelectionne
        {
            get => _livreSelectionne;
            set
            {
                SetProperty(ref _livreSelectionne, value);
                if (value != null)
                {
                    Titre = value.Titre;
                    Auteur = value.Auteur;
                    Annee = value.Annee.ToString();
                    Genre = value.Genre;
                    Lu = value.Lu;
                }
            }
        }

        public string Titre
        {
            get => _titre;
            set => SetProperty(ref _titre, value);
        }

        public string Auteur
        {
            get => _auteur;
            set => SetProperty(ref _auteur, value);
        }

        public string Annee
        {
            get => _annee;
            set => SetProperty(ref _annee, value);
        }

        public string Genre
        {
            get => _genre;
            set => SetProperty(ref _genre, value);
        }

        public bool Lu
        {
            get => _lu;
            set => SetProperty(ref _lu, value);
        }

        public string Recherche
        {
            get => _recherche;
            set
            {
                SetProperty(ref _recherche, value);
                FiltrerLivres();
            }
        }

        public int TotalLivres
        {
            get => _totalLivres;
            set => SetProperty(ref _totalLivres, value);
        }

        public int LivresLusCount
        {
            get => _livresLus;
            set => SetProperty(ref _livresLus, value);
        }

        public double PourcentageLus
        {
            get => _pourcentageLus;
            set => SetProperty(ref _pourcentageLus, value);
        }

        // Méthodes privées

        /// <summary>
        /// Valide les données saisies
        /// </summary>
        private bool ValiderDonnees(out List<string> erreurs)
        {
            erreurs = new List<string>();
            const int yearCourant = 2026;

            if (string.IsNullOrWhiteSpace(Titre) || Titre.Length < 2)
            {
                erreurs.Add("Le Titre doit contenir au moins 2 caractères.");
            }

            if (string.IsNullOrWhiteSpace(Auteur) || Auteur.Length < 2)
            {
                erreurs.Add("L'Auteur doit contenir au moins 2 caractères.");
            }

            if (!int.TryParse(Annee, out int annee))
            {
                erreurs.Add("L'Année doit être un nombre valide.");
            }
            else if (annee < 1800 || annee > yearCourant)
            {
                erreurs.Add($"L'Année doit être comprise entre 1800 et {yearCourant}.");
            }

            return erreurs.Count == 0;
        }

        /// <summary>
        /// Affiche les erreurs de validation
        /// </summary>
        private void AfficherErreurs(List<string> erreurs)
        {
            if (erreurs.Count > 0)
            {
                string messageErreur = "Erreurs de validation:\n\n" + string.Join("\n", erreurs);
                MessageBox.Show(messageErreur, "Erreur de Validation", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Charge tous les livres depuis la base de données
        /// </summary>
        private void ChargerLivres()
        {
            var livresDb = _repository.GetAllLivres();
            _livres.Clear();
            foreach (var livre in livresDb)
            {
                _livres.Add(livre);
            }
            FiltrerLivres();
            MettreAJourStatistiques();
        }

        /// <summary>
        /// Filtre les livres en fonction de la recherche
        /// </summary>
        private void FiltrerLivres()
        {
            if (string.IsNullOrWhiteSpace(Recherche))
            {
                LivresFiltres = new ObservableCollection<Livre>(_livres);
            }
            else
            {
                var rechercheLower = Recherche.ToLower();
                var livresFiltres = _livres.Where(l =>
                    l.Titre.ToLower().Contains(rechercheLower) ||
                    l.Auteur.ToLower().Contains(rechercheLower) ||
                    l.Genre.ToLower().Contains(rechercheLower)
                ).ToList();

                LivresFiltres = new ObservableCollection<Livre>(livresFiltres);
            }
        }

        /// <summary>
        /// Met à jour les statistiques
        /// </summary>
        private void MettreAJourStatistiques()
        {
            TotalLivres = _repository.GetTotalLivres();
            LivresLusCount = _repository.GetLivresLus();
            PourcentageLus = TotalLivres > 0 ? Math.Round((double)LivresLusCount / TotalLivres * 100, 2) : 0;
        }

        /// <summary>
        /// Ajoute un nouveau livre
        /// </summary>
        private void AjouterLivre()
        {
            if (ValiderDonnees(out var erreurs))
            {
                try
                {
                    var nouveauLivre = new Livre
                    {
                        Titre = Titre,
                        Auteur = Auteur,
                        Annee = int.Parse(Annee),
                        Genre = Genre,
                        Lu = Lu
                    };

                    _repository.AddLivre(nouveauLivre);
                    ChargerLivres();
                    ReinitialiserFormulaire();
                    MessageBox.Show("Livre ajouté avec succès!", "Succès", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Erreur lors de l'ajout: {ex.Message}", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            else
            {
                AfficherErreurs(erreurs);
            }
        }

        /// <summary>
        /// Modifie le livre sélectionné
        /// </summary>
        private void ModifierLivre()
        {
            if (LivreSelectionne == null)
            {
                MessageBox.Show("Veuillez sélectionner un livre à modifier.", "Erreur", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (ValiderDonnees(out var erreurs))
            {
                try
                {
                    LivreSelectionne.Titre = Titre;
                    LivreSelectionne.Auteur = Auteur;
                    LivreSelectionne.Annee = int.Parse(Annee);
                    LivreSelectionne.Genre = Genre;
                    LivreSelectionne.Lu = Lu;

                    _repository.UpdateLivre(LivreSelectionne);
                    ChargerLivres();
                    ReinitialiserFormulaire();
                    MessageBox.Show("Livre modifié avec succès!", "Succès", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Erreur lors de la modification: {ex.Message}", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            else
            {
                AfficherErreurs(erreurs);
            }
        }

        /// <summary>
        /// Supprime le livre sélectionné
        /// </summary>
        private void SupprimerLivre()
        {
            if (LivreSelectionne == null)
            {
                MessageBox.Show("Veuillez sélectionner un livre à supprimer.", "Erreur", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var resultat = MessageBox.Show("Êtes-vous sûr de vouloir supprimer ce livre?", "Confirmation", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (resultat == MessageBoxResult.Yes)
            {
                try
                {
                    _repository.DeleteLivre(LivreSelectionne.Id);
                    ChargerLivres();
                    ReinitialiserFormulaire();
                    MessageBox.Show("Livre supprimé avec succès!", "Succès", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Erreur lors de la suppression: {ex.Message}", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        /// <summary>
        /// Réinitialise le formulaire
        /// </summary>
        private void ReinitialiserFormulaire()
        {
            Titre = string.Empty;
            Auteur = string.Empty;
            Annee = string.Empty;
            Genre = "Roman";
            Lu = false;
            LivreSelectionne = null;
        }
    }
}
