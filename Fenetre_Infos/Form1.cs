using LibVLCSharp.Shared;
using System.Text.Json;

using WinFormsApp3;



namespace Fenetre_Infos
{
    public partial class Fenetre_Infos : Form
    {

        Form form_principale;
        Lecteur fenetre;
        private object value;

        public Fenetre_Infos(Form principale, string? titreFilm)
        {

            InitializeComponent();
            form_principale = principale;

            var media = new Media(new LibVLC(), "C:\\Temp\\Action_ou_Vrit.mp4");
            media.Parse(MediaParseOptions.ParseLocal);



            FilmInfos lesFilms = JsonSerializer.Deserialize<FilmInfos>(File.ReadAllText("C:\\Temp\\Films.json"));

            string jsonString = File.ReadAllText("C:\\Temp\\Films.json");


            using JsonDocument doc = JsonDocument.Parse(jsonString);
            JsonElement root = doc.RootElement;


            JsonElement Film = root.GetProperty("films")[0];


            labelNom.Text = Film.GetProperty("titre").GetString();
            labelDate.Text = Film.GetProperty("date_de_sortie").GetString();
            labelAuteur.Text = Film.GetProperty("realisateur").GetString();
            textBoxResume.Text = Film.GetProperty("resume").GetString();
            var acteurs = Film.GetProperty("acteurs");
            for ( int i = 0; i < acteurs.GetArrayLength(); i++)
            {
                textBox1.Text += acteurs[i].GetString() + Environment.NewLine;
            }   
            //pictureBox1.Image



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
