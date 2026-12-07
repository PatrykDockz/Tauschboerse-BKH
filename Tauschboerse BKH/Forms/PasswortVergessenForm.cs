using TauschboerseBKH.Data;
using TauschboerseBKH.Services;

namespace TauschboerseBKH.Forms;

internal sealed class PasswortVergessenForm : Form
{
    private readonly TextBox txtEmail = new() { MaxLength = 125 };
    private readonly TextBox txtPasswort = new() { UseSystemPasswordChar = true, MaxLength = 100 };
    private readonly TextBox txtPasswort2 = new() { UseSystemPasswordChar = true, MaxLength = 100 };

    public string Email { get; private set; } = "";

    public PasswortVergessenForm()
    {
        var tabelle = Ui.Formular();
        Ui.Ueberschrift(tabelle, "Passwort zurücksetzen");
        Ui.Zeile(tabelle, "Anmeldename / E-Mail", txtEmail);
        Ui.Zeile(tabelle, "Neues Passwort", txtPasswort);
        Ui.Zeile(tabelle, "Passwort wiederholen", txtPasswort2);

        var abbrechen = Ui.Knopf("Abbrechen");
        abbrechen.DialogResult = DialogResult.Cancel;
        var bestaetigen = Ui.Knopf("Bestätigen").Hauptaktion();
        bestaetigen.Click += (_, _) => Bestaetigen();

        Ui.Dialog(this, "Passwort vergessen", new Size(520, 280), tabelle, Ui.Knopfleiste(null, abbrechen, bestaetigen));
        AcceptButton = bestaetigen;
        CancelButton = abbrechen;
    }

    private void Bestaetigen()
    {
        var email = txtEmail.Text.Trim();
        if (!MailService.IstGueltigeAdresse(email))
        {
            Ui.Hinweis(this, "Bitte eine gültige E-Mail-Adresse als Anmeldenamen eingeben.");
            return;
        }

        if (txtPasswort.Text.Length < RegistrierenForm.MindestLaengePasswort)
        {
            Ui.Hinweis(this, $"Das Passwort muss mindestens {RegistrierenForm.MindestLaengePasswort} Zeichen lang sein.");
            return;
        }

        if (txtPasswort.Text != txtPasswort2.Text)
        {
            Ui.Hinweis(this, "Die beiden Passwörter stimmen nicht überein.");
            return;
        }

        try
        {
            if (!NutzerRepository.PasswortZuruecksetzen(email, txtPasswort.Text))
            {
                Ui.Fehler(this, "Diese E-Mail-Adresse ist nicht registriert.");
                return;
            }

            Email = email;
            DialogResult = DialogResult.OK;
        }
        catch (Exception ex)
        {
            Ui.Fehler(this, "Das Passwort konnte nicht zurückgesetzt werden:\n" + ex.Message);
        }
    }
}
