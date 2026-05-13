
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
           

            pictureBox1.Load(_film.image);

            textBoxGenres.Text = string.Join(", ", _film.genres);




        }

        public Fenetre_Infos(object value)
        {
            this.value = value;
        }

        private void lancerLecture_Click(object sender, EventArgs e)
        {
            fenetre = new Lecteur(afficherPrincipale, this.Show);
            fenetre.Show();
            form_principale.Hide();
            this.Hide();
        }

        private void afficherPrincipale()
        {
            form_principale.Show();
        }

        private void btnRetourArriere_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
