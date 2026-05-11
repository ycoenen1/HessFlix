
using System.Net;
using System.Net.Mail;
using WinFormsApp3;

namespace HessFlix2
{
    using Fenetre_Infos;
    public partial class Fenetre_Principale : Form
    {
        public Fenetre_Principale()
        {

            InitializeComponent();
            this.WindowState = FormWindowState.Maximized;
            pictureBox36.Tag = "Action ou Vérité";


        }
        
        private void Bar_Recherche_TextChanged(object sender, EventArgs e)
        {
            // code recherhce tapez nom du film 
        }

        private void BTN_Recherche_Click(object sender, EventArgs e)
        {
            // si recherche changer  fait la rechehr dans le json pour voir si match sinon renvoie un erreur pour recherche et renvoie Titre film si ok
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


        private void pictureBox36_Click(object sender, EventArgs e)
        {
            PictureBox pb = (PictureBox)sender;

            string titreFilm = pb.Tag?.ToString();

            Fenetre_Infos fenetre = new Fenetre_Infos(this, titreFilm);

            fenetre.ShowDialog();
        }


    }
}
