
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
        List<FilmInfo> resultat = new List<FilmInfo>();
        /// <summary>
        /// ouvre la fenetre principale de l'application, qui affiche tous les films disponibles, 
        /// et permet d'accéder à la fenetre d'information de chaque film en cliquant sur son image.
        /// Elle contient aussi une barre de recherche pour trouver un film rapidement, et un 
        /// formulaire pour envoyer une suggestion par mail.
        /// </summary>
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
                pb.LoadAsync(film.image);
                pb.Tag = film;
                pb.Click += Pb_Click;
                flowLayoutPanel1.Controls.Add(pb);



            }



        }
        /// <summary>
        /// Cette méthode ouvre la fenetre des informations du film que l'utilisateur a clické
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Pb_Click(object? sender, EventArgs e)
        {
            PictureBox pb = sender as PictureBox;
            FilmInfo film = pb.Tag as FilmInfo;
            Form fenetreInfos = new Fenetre_Infos(this, film);
            fenetreInfos.Show();
        }
        /// <summary>
        /// Cette méthode permet d'envoyer une suggestion par mail à l'adresse mail suivante:
        /// hessflix67@gmail.com
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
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
                mail.From = new MailAddress("hessflix67@gmail.com");
                mail.To.Add("hessflix67@gmail.com");
                mail.Subject = "Nouvelle suggestion HessFlix";

                mail.Body =
                 $@"📩 Nouvelle suggestion reçue

                 👤 Pseudo : {pseudo}
                 🎬 Suggestion : {suggestion}

                 Envoyé depuis l'application HessFlix";

                SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587);
                smtp.Credentials = new NetworkCredential(
                    "hessflix67@gmail.com",
                    "lpkj ydcp rfiz fqql"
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
        /// <summary>
        /// Cette méthode permet de faire une recherche dans la barre de recherche, et d'afficher 
        /// les résultats dans le flowLayoutRecherche. Elle est déclenchée à chaque fois que le 
        /// texte de la barre de recherche change. Elle parcourt tous les films, et affiche 
        /// ceux dont le titre contient le texte recherché.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Bar_Recherche_TextChanged(object sender, EventArgs e)
        {
            string recherche = Bar_Recherche.Text.Trim().ToLower();


            if (recherche == "")
            {
                flowLayoutRecherche.Visible = false;
                flowLayoutRecherche.Controls.Clear();
                resultat.Clear();
                return;
            }

  
            flowLayoutRecherche.Controls.Clear();
            resultat.Clear();

       
            foreach (FilmInfo film in tousLesFilms.films)
            {
                string nomFilm = film.titre.ToLower();

                if (nomFilm.Contains(recherche))
                {
                    resultat.Add(film);
                }
            }

           
            if (resultat.Count == 0)
            {
                flowLayoutRecherche.Visible = false;
                return;
            }
            flowLayoutRecherche.Visible = true;

            foreach (FilmInfo f in resultat)
            {
                PictureBox pb = new PictureBox();

                pb.Width = 75;
                pb.Height = 105;
                pb.SizeMode = PictureBoxSizeMode.StretchImage;

                try
                {
                    pb.LoadAsync(f.image); // 
                }
                catch { }

                pb.Tag = f;
                pb.Click += Pb_Click;

                flowLayoutRecherche.Controls.Add(pb);
            }

        }
       
    }
}
