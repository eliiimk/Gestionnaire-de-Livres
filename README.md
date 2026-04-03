Eli Moktar B3 DEV
# Gestionnaire de Livres

Projet .NET avec 3 implémentations différentes.

## Structure

- **Partie1-WinForms** — Application WinForms avec interface manuelle
- **Partie2-WPF** — Application WPF avec MVVM et SQLite
- **Partie3-MAUI** — Application mobile avec CollectionView

## Installation

```bash
cd Partie1-WinForms
dotnet build
dotnet run
```

```bash
cd Partie2-WPF
dotnet build
dotnet run
```

```bash
cd Partie3-MAUI
dotnet build -f net8.0-maccatalyst
dotnet run -f net8.0-maccatalyst
```

## Fonctionnalités

### WinForms
J'ai tout fait sans le designer.J'ai créé mes boutons et mes textes directement dans le code C#.J'ai fait une boucle qui vérifie tout d'un coup. Si l'année n'est pas entre 1800 et 2026 ou si le titre est trop court, une seule fenêtre d'erreur s'affiche avec la liste complèteLe double-clic sur un livre remplit le formulaire tout seul pour qu'on puisse le modifier vite.

### WPF
J'ai utilisé le MVVM strict.Mon fichier XAML s'occupe du visuel et mon ViewModel s'occupe des calculs, sans aucun mélange.J'ai créé un fichier SQLite pour que les livres soient enregistrés même si on éteint l'ordi.J'utilise des paramètres SQL pour que ce soit sécurisé.La barre de recherche filtre la liste à chaque lettre tapée. Les stats en bas (total, % de lus) se mettent à jour dès qu'on touche à un livre

### MAUI
J'ai utilisé une CollectionView pour que ça ressemble à une vraie appli mobile.J'ai créé un "Converter".C'est un petit script qui regarde le genre du livre (SF, Roman, etc.) et qui choisit la bonne couleur de badge automatiquement.Il y a un bouton spécial pour n'afficher que les livres "Lus", c'est plus pratique pour s'y retrouver

### Bonus
RelayCommand : J'ai complété le code pour que les boutons s'activent ou se grisent tout seuls selon la situation