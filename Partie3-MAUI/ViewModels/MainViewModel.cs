using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using GestionnaireLivresMAUI;

namespace GestionnaireLivresMAUI.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private ObservableCollection<Livre> livres = new();
        private ObservableCollection<Livre> livresFiltres = new();
        private bool afficherLivresLus;

        public ObservableCollection<Livre> Livres => livres;
        public ObservableCollection<Livre> LivresFiltres => livresFiltres;

        public bool AfficherLivresLus
        {
            get => afficherLivresLus;
            set { if (afficherLivresLus != value) { afficherLivresLus = value; OnPropertyChanged(); FiltrerLivres(); } }
        }

        public MainViewModel()
        {
            InitialiserLivres();
        }

        private void InitialiserLivres()
        {
            livres.Add(new Livre { Id = 1, Titre = "Les Misérables", Auteur = "Victor Hugo", Annee = 1862, Genre = "Roman", Lu = true });
            livres.Add(new Livre { Id = 2, Titre = "Fondation", Auteur = "Isaac Asimov", Annee = 1951, Genre = "SF", Lu = true });
            livres.Add(new Livre { Id = 3, Titre = "Le Seigneur des Anneaux", Auteur = "Tolkien", Annee = 1954, Genre = "Fantasy", Lu = false });
            livres.Add(new Livre { Id = 4, Titre = "Assassinat sur le Nil", Auteur = "Agatha Christie", Annee = 1937, Genre = "Policier", Lu = true });
            livres.Add(new Livre { Id = 5, Titre = "L'Odyssée", Auteur = "Homère", Annee = 800, Genre = "Autre", Lu = false });
            livres.Add(new Livre { Id = 6, Titre = "1984", Auteur = "George Orwell", Annee = 1949, Genre = "SF", Lu = false });
            livres.Add(new Livre { Id = 7, Titre = "Le Hobbit", Auteur = "Tolkien", Annee = 1937, Genre = "Fantasy", Lu = true });
            livres.Add(new Livre { Id = 8, Titre = "Dune", Auteur = "Frank Herbert", Annee = 1965, Genre = "SF", Lu = false });

            FiltrerLivres();
        }

        private void FiltrerLivres()
        {
            livresFiltres.Clear();
            var filtered = afficherLivresLus ? livres.Where(l => l.Lu) : livres;
            foreach (var livre in filtered)
                livresFiltres.Add(livre);
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
