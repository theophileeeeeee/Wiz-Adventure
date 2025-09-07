using UnityEngine;
using TMPro;
using System.Net;
using System.Net.Mail;

public class TakeInfos : MonoBehaviour
{
    public TMP_InputField inputField1;
    public TMP_InputField inputField2;
    public string destinataire = "tonadresse@gmail.com";
    public string destinataire2= "autreadresse@gmail.com";
    public string smtpServeur = "smtp.gmail.com";
    public int smtpPort = 587;
    public string smtpUser = "tonadresse@gmail.com";
    public string smtpPassword = "ton_mot_de_passe_application";

    public void EnvoyerInfos()
    {
        string contenu1 = inputField1.text;
        string contenu2 = inputField2.text;

        MailMessage mail = new MailMessage();
        mail.From = new MailAddress(smtpUser);
        mail.To.Add(destinataire);
        mail.To.Add(destinataire2);
        mail.Subject = $"Joueur Wizard'Venture :{contenu2}";
        mail.Body = $"Nom de la partie : {contenu1}\nPseudo : {contenu2}\nWizard'Venture 2024-Tous droits réservés\n\nDeveloppé par Théophile et Gaspard" ;

        SmtpClient smtpServer = new SmtpClient(smtpServeur);
        smtpServer.Port = smtpPort;
        smtpServer.Credentials = new NetworkCredential(smtpUser, smtpPassword) as ICredentialsByHost;
        smtpServer.EnableSsl = true;

        try
        {
            smtpServer.Send(mail);
            Debug.Log("Mail envoyé !");
        }
        catch (System.Exception e)
        {
            Debug.LogError("Erreur envoi mail : " + e.Message);
        }
    }
}