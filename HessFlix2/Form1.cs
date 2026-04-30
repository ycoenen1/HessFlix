using System.Net;
using System.Net.Mail;

namespace HessFlix2
{
    public partial class Fenetre_Principale : Form
    {
        public Fenetre_Principale()
        {
            InitializeComponent();
        }

        private void Bar_Recherche_TextChanged(object sender, EventArgs e)
        {

        }

        private void BTN_Recherche_Click(object sender, EventArgs e)
        {

        }

        private void lblTitre_Click(object sender, EventArgs e)
        {
            MessageBox.Show("HessFlix 🎬");
        }

        private void btnEnvoyer_Click(object sender, EventArgs e)
        {
            try
            {
                string suggestion = txtSuggestion.Text;

                if (string.IsNullOrWhiteSpace(suggestion))
                {
                    MessageBox.Show("Veuillez écrire une suggestion !");
                    return;
                }

                MailMessage mail = new MailMessage();

                // ===== EXPÉDITEUR =====
                mail.From = new MailAddress("jobletw@gmail.com");

                // ===== DESTINATAIRE =====
                mail.To.Add("willy.joblet@lyceeastier.com");

                mail.Subject = "Suggestion HessFlix";
                mail.Body = "Nouvelle suggestion : " + suggestion;

                // ===== SMTP GMAIL =====
                SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587);

                smtp.Credentials = new NetworkCredential(
                    "jobletw@gmail.com",
                    "xssf omgv baiv ysbj"
                );

                smtp.EnableSsl = true;

                smtp.Send(mail);

                MessageBox.Show("Suggestion envoyée !");
                txtSuggestion.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message);
            }
        }
    }
}
