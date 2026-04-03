using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace GestionnaireLivresWinForms
{
    public partial class Form1 : Form
    {
        private List<Livre> livres = new();
        private int indexEdition = -1;

        public class Livre
        {
            public string Titre { get; set; }
            public string Auteur { get; set; }
            public int Annee { get; set; }
            public string Genre { get; set; }
            public bool Lu { get; set; }
        }

        public Form1()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Gestionnaire de Livres";
            this.Width = 800;
            this.Height = 600;
            this.StartPosition = FormStartPosition.CenterScreen;

            Label labelTitre = new Label { Text = "Titre:", Left = 20, Top = 20, Width = 60 };
            TextBox textBoxTitre = new TextBox { Left = 90, Top = 20, Width = 200, Name = "TextBoxTitre" };

            Label labelAuteur = new Label { Text = "Auteur:", Left = 20, Top = 60, Width = 60 };
            TextBox textBoxAuteur = new TextBox { Left = 90, Top = 60, Width = 200, Name = "TextBoxAuteur" };

            Label labelAnnee = new Label { Text = "Année:", Left = 20, Top = 100, Width = 60 };
            TextBox textBoxAnnee = new TextBox { Left = 90, Top = 100, Width = 200, Name = "TextBoxAnnee" };

            Label labelGenre = new Label { Text = "Genre:", Left = 20, Top = 140, Width = 60 };
            ComboBox comboBoxGenre = new ComboBox { Left = 90, Top = 140, Width = 200, DropDownStyle = ComboBoxStyle.DropDownList, Name = "ComboBoxGenre" };
            comboBoxGenre.Items.AddRange(new[] { "Roman", "SF", "Fantasy", "Policier", "Autre" });

            CheckBox checkBoxLu = new CheckBox { Text = "Lu?", Left = 90, Top = 180, Width = 100, Name = "CheckBoxLu" };

            Button buttonAjouter = new Button { Text = "Ajouter", Left = 90, Top = 220, Width = 80, BackColor = Color.LightGreen, Name = "ButtonAjouter" };
            buttonAjouter.Click += ButtonAjouter_Click;

            Button buttonModifier = new Button { Text = "Modifier", Left = 180, Top = 220, Width = 80, BackColor = Color.LightBlue, Name = "ButtonModifier" };
            buttonModifier.Click += ButtonModifier_Click;

            Button buttonSupprimer = new Button { Text = "Supprimer", Left = 270, Top = 220, Width = 80, BackColor = Color.LightCoral, Name = "ButtonSupprimer" };
            buttonSupprimer.Click += ButtonSupprimer_Click;

            Label labelLivres = new Label { Text = "Livres:", Left = 20, Top = 270, Width = 60 };
            ListBox listBoxLivres = new ListBox { Left = 20, Top = 290, Width = 720, Height = 250, Name = "ListBoxLivres" };
            listBoxLivres.DoubleClick += ListBoxLivres_DoubleClick;

            this.Controls.Add(labelTitre);
            this.Controls.Add(textBoxTitre);
            this.Controls.Add(labelAuteur);
            this.Controls.Add(textBoxAuteur);
            this.Controls.Add(labelAnnee);
            this.Controls.Add(textBoxAnnee);
            this.Controls.Add(labelGenre);
            this.Controls.Add(comboBoxGenre);
            this.Controls.Add(checkBoxLu);
            this.Controls.Add(buttonAjouter);
            this.Controls.Add(buttonModifier);
            this.Controls.Add(buttonSupprimer);
            this.Controls.Add(labelLivres);
            this.Controls.Add(listBoxLivres);
        }

        private void ButtonAjouter_Click(object sender, EventArgs e)
        {
            if (ValiderDonnees(out List<string> erreurs))
            {
                var livre = new Livre
                {
                    Titre = this.Controls["TextBoxTitre"].Text,
                    Auteur = this.Controls["TextBoxAuteur"].Text,
                    Annee = int.Parse(this.Controls["TextBoxAnnee"].Text),
                    Genre = this.Controls["ComboBoxGenre"].Text,
                    Lu = ((CheckBox)this.Controls["CheckBoxLu"]).Checked
                };

                livres.Add(livre);
                MettreAJourListBox();
                ReinitialiserFormulaire();
            }
            else
            {
                AfficherErreurs(erreurs);
            }
        }

        private void ButtonModifier_Click(object sender, EventArgs e)
        {
            ListBox listBoxLivres = (ListBox)this.Controls["ListBoxLivres"];
            if (listBoxLivres.SelectedIndex == -1)
            {
                MessageBox.Show("Sélectionnez un livre à modifier.", "Info");
                return;
            }

            if (ValiderDonnees(out List<string> erreurs))
            {
                int index = listBoxLivres.SelectedIndex;
                livres[index] = new Livre
                {
                    Titre = this.Controls["TextBoxTitre"].Text,
                    Auteur = this.Controls["TextBoxAuteur"].Text,
                    Annee = int.Parse(this.Controls["TextBoxAnnee"].Text),
                    Genre = this.Controls["ComboBoxGenre"].Text,
                    Lu = ((CheckBox)this.Controls["CheckBoxLu"]).Checked
                };

                MettreAJourListBox();
                ReinitialiserFormulaire();
            }
            else
            {
                AfficherErreurs(erreurs);
            }
        }

        private void ButtonSupprimer_Click(object sender, EventArgs e)
        {
            ListBox listBoxLivres = (ListBox)this.Controls["ListBoxLivres"];
            if (listBoxLivres.SelectedIndex == -1)
            {
                MessageBox.Show("Sélectionnez un livre à supprimer.", "Info");
                return;
            }

            DialogResult result = MessageBox.Show("Êtes-vous sûr de vouloir supprimer ce livre?", "Confirmation", MessageBoxButtons.YesNo);
            if (result == DialogResult.Yes)
            {
                livres.RemoveAt(listBoxLivres.SelectedIndex);
                MettreAJourListBox();
                ReinitialiserFormulaire();
            }
        }

        private void ListBoxLivres_DoubleClick(object sender, EventArgs e)
        {
            ListBox listBoxLivres = (ListBox)this.Controls["ListBoxLivres"];
            if (listBoxLivres.SelectedIndex == -1) return;

            Livre livre = livres[listBoxLivres.SelectedIndex];
            this.Controls["TextBoxTitre"].Text = livre.Titre;
            this.Controls["TextBoxAuteur"].Text = livre.Auteur;
            this.Controls["TextBoxAnnee"].Text = livre.Annee.ToString();
            this.Controls["ComboBoxGenre"].Text = livre.Genre;
            ((CheckBox)this.Controls["CheckBoxLu"]).Checked = livre.Lu;
        }

        private bool ValiderDonnees(out List<string> erreurs)
        {
            erreurs = new List<string>();

            string titre = this.Controls["TextBoxTitre"].Text.Trim();
            if (titre.Length < 2) erreurs.Add("Titre: minimum 2 caractères");

            string auteur = this.Controls["TextBoxAuteur"].Text.Trim();
            if (auteur.Length < 2) erreurs.Add("Auteur: minimum 2 caractères");

            if (!int.TryParse(this.Controls["TextBoxAnnee"].Text, out int annee) || annee < 1800 || annee > 2026)
                erreurs.Add("Année: nombre entre 1800 et 2026");

            if (this.Controls["ComboBoxGenre"].Text == "")
                erreurs.Add("Genre: obligatoire");

            return erreurs.Count == 0;
        }

        private void AfficherErreurs(List<string> erreurs)
        {
            string message = string.Join("\n", erreurs);
            MessageBox.Show(message, "Erreurs de validation");
        }

        private void MettreAJourListBox()
        {
            ListBox listBoxLivres = (ListBox)this.Controls["ListBoxLivres"];
            listBoxLivres.Items.Clear();

            foreach (var livre in livres)
            {
                string status = livre.Lu ? "[Lu]" : "[Non lu]";
                listBoxLivres.Items.Add($"{livre.Titre} - {livre.Auteur} ({livre.Annee}) [{livre.Genre}] {status}");
            }
        }

        private void ReinitialiserFormulaire()
        {
            this.Controls["TextBoxTitre"].Text = "";
            this.Controls["TextBoxAuteur"].Text = "";
            this.Controls["TextBoxAnnee"].Text = "";
            this.Controls["ComboBoxGenre"].Text = "";
            ((CheckBox)this.Controls["CheckBoxLu"]).Checked = false;
            ((ListBox)this.Controls["ListBoxLivres"]).SelectedIndex = -1;
        }
    }
}
