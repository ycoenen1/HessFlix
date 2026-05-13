
using System.Text.Json;

using WinFormsApp3;



namespace Fenetre_Infos
{
    public partial class Fenetre_Infos : Form
    {

        Form form_principale;
        Lecteur fenetre;
        private object value;
        private FilmInfo _film;
        /// <summary>
        /// ouvre la fenetre des infos du film et les affiches. Une fois le bouton lecture clické 
        /// le film se lance
        /// </summary>
        /// <param name="principale"></param>
        /// <param name="film"></param>
        public Fenetre_Infos(Form principale, FilmInfo film)
        {

            InitializeComponent();
            form_principale = principale;
            _film = film;




            FilmInfos lesFilms = JsonSerializer.Deserialize<FilmInfos>(File.ReadAllText("C:\\Temp\\Films.json"));

       
            labelNom.Text = _film.titre;
             labelAuteur.Text = _film.realisateur;
            labelAuteur.Text = _film.date_de_sortie;
           textBoxResume.Text = _film.resume;
               textBox1.Text = string.Join(", ", _film.acteurs);
           

            pictureBox1.LoadAsync(_film.image);

            textBoxGenres.Text = string.Join(", ", _film.genres);




        }

        public Fenetre_Infos(object value)
        {
            this.value = value;
        }
        /// <summary>
        /// cette méthode lance la lecture du film selectionné
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void lancerLecture_Click(object sender, EventArgs e)
        {
            fenetre = new Lecteur(afficherPrincipale, this.Show);
            fenetre.Show();
            form_principale.Hide();
            this.Hide();
        }
        /// <summary>
        /// cette methode affiche
        /// </summary>
        private void afficherPrincipale()
        {
            form_principale.Show();
        }
        /// <summary>
        /// quand le bouton est cliquel'utilisateur retourne à la fenetre principale de l'application, qui affiche tous les films disponibles,
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnRetourArriere_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
