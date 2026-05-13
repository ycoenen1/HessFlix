
using System.Net;
using System.Net.Mail;
using WinFormsApp3;

namespace HessFlix2
{
    using Fenetre_Infos;
    using System.Text.Json;

    public partial class Fenetre_Principale : Form
    {
        FilmInfos tousLesFilms = JsonSerializer.Deserialize<FilmInfos>(File.ReadAllText("C:\\Temp\\Films.json"));
     
        public Fenetre_Principale()
        {

            InitializeComponent();
            this.WindowState = FormWindowState.Maximized;
            

            foreach (var film in tousLesFilms.films)
            {
                PictureBox pb = new PictureBox();
                pb.Width = 150;
                pb.Height = 220;
                pb.SizeMode = PictureBoxSizeMode.StretchImage;
                pb.Load(film.image);
                pb.Tag = film;
                pb.Click += Pb_Click;
                flowLayoutPanel1.Controls.Add(pb);


            }



        }

        private void Pb_Click(object? sender, EventArgs e)
        {
            PictureBox pb = sender as PictureBox;
            FilmInfo film = pb.Tag as FilmInfo;
            Form fenetreInfos = new Fenetre_Infos(this, film);
            fenetreInfos.Show();
        }

        private void btnEnvoyer_Click(object sender, EventArgs e)
        {
            try
            {
                string pseudo = Pseudo_Sugestion.Text;
                string suggestion = txtSuggestion.Text;

                if (string.IsNullOrWhiteSpace(pseudo) || string.IsNullOrWhiteSpace(suggestion))
                {
                    MessageBox.Show("Remplis le pseudo et la suggestion !");
                    return;
                }

                MailMessage mail = new MailMessage();
                mail.From = new MailAddress("jobletw@gmail.com");
                mail.To.Add("willy.joblet@lyceeastier.com");
                mail.Subject = "Nouvelle suggestion HessFlix";

                mail.Body =
                 $@"📩 Nouvelle suggestion reçue

                 👤 Pseudo : {pseudo}
                 🎬 Suggestion : {suggestion}

                 Envoyé depuis l'application HessFlix";

                SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587);
                smtp.Credentials = new NetworkCredential(
                    "jobletw@gmail.com",
                    "xssf omgv baiv ysbj"
                );
                smtp.EnableSsl = true;

                smtp.Send(mail);

                MessageBox.Show("Suggestion envoyée !");
                txtSuggestion.Clear();
                Pseudo_Sugestion.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur envoi mail : " + ex.Message);
            }


        }

        private void Bar_Recherche_TextChanged(object sender, EventArgs e)
        {
            
            flowLayoutRecherche.Visible = true;
            flowLayoutRecherche.Controls.Clear();
            string recherche = Bar_Recherche.Text.ToLower();
            List<FilmInfo> resultat = new List<FilmInfo>();
            resultat.Clear();
            foreach ( FilmInfo film in tousLesFilms.films)
            {
                string nomFilm = film.titre.ToLower();
                if (nomFilm.Contains(recherche))
                {
                    resultat.Add(film);
                }
            }
            foreach (FilmInfo f in resultat)
            {
                PictureBox pb = new PictureBox();
                pb.Width = 75;
                pb.Height = 110;
                pb.SizeMode = PictureBoxSizeMode.StretchImage;
                pb.Load(f.image);
                pb.Tag = f;
                pb.Click += Pb_Click;
                flowLayoutRecherche.Controls.Add(pb);
            }

        }
    }
}
