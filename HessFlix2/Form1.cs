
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
            this.FormBorderStyle = FormBorderStyle.None;
        }


        private void Bar_Recherche_TextChanged(object sender, EventArgs e)
        {

        }

        private void BTN_Recherche_Click(object sender, EventArgs e)
        {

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


        private void pictureBox1_Click(object sender, EventArgs e)
        {
            Fenetre_Infos fenetre = new Fenetre_Infos(this);
            fenetre.ShowDialog();
        }
    }
}
