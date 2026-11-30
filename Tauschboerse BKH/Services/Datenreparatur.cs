using System.Data.OleDb;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using TauschboerseBKH.Data;

namespace TauschboerseBKH.Services;

/// <summary>
/// Beim Start: repariert die fehlerhaften Gültigkeitsregeln der Datenbank und ergänzt Testdaten samt Testbildern.
/// Alle Schritte sind idempotent; Fehler (z. B. schreibgeschützte Datenbank) werden ignoriert.
/// </summary>
internal static class Datenreparatur
{
    // Die Regeln lauteten "u_title" In (...) - in Anführungszeichen ist das ein Text statt der Spalte,
    // die Regel war dadurch nie erfüllbar und jeder Eintrag wurde abgelehnt.
    private static readonly (string Tabelle, string Feld, string Regel, string Text)[] Regeln =
    {
        ("contact", "u_title", "[u_title] In (\"Herr\",\"Frau\",\"\")", "Anrede: Herr oder Frau."),
        ("item", "i_status", "[i_status] In (\"verfügbar\",\"reserviert\",\"ausverkauft\")",
            "Status: verfügbar, reserviert oder ausverkauft."),
    };

    public static void Ausfuehren()
    {
        try
        {
            RegelnReparieren();
        }
        catch
        {
            // DAO nicht verfügbar: Regeln müssen dann in Access korrigiert werden.
        }

        try
        {
            TestdatenErgaenzen();
        }
        catch
        {
            // Testdaten sind optional.
        }
    }

    private static void RegelnReparieren()
    {
        var typ = Type.GetTypeFromProgID("DAO.DBEngine.120");
        if (typ is null || !File.Exists(Konfiguration.DatenbankPfad))
        {
            return;
        }

        dynamic engine = Activator.CreateInstance(typ)!;
        dynamic db = engine.OpenDatabase(Konfiguration.DatenbankPfad);
        try
        {
            foreach (var (tabelle, feldName, regel, text) in Regeln)
            {
                dynamic feld = db.TableDefs[tabelle].Fields[feldName];
                string aktuell = feld.ValidationRule ?? "";
                if (aktuell.StartsWith('"'))
                {
                    feld.ValidationRule = regel;
                    feld.ValidationText = text;
                }
            }
        }
        finally
        {
            db.Close();
        }
    }

    private static void TestdatenErgaenzen()
    {
        using var verbindung = Datenbank.Oeffnen();

        // Kategorien
        foreach (var (name, beschreibung) in new[]
        {
            ("Buch", "Bücher, Zeitschriften, Manga"), ("DVD", "Alle Genres"), ("Technik", "Technik und Elektronik"),
            ("Pflanzen", "Pflanzen und Gartenzubehör"), ("Spiele", "Karten- und Brettspiele"),
            ("Musik", "CDs, Schallplatten, Instrumente"), ("Divers", "Keiner Kategorie zuweisbar"),
        })
        {
            if (Anzahl(verbindung, "SELECT COUNT(*) FROM category WHERE ca_name = ?", name) == 0)
            {
                Datenbank.Ausfuehren(new OleDbCommand("INSERT INTO category (ca_name, ca_desc) VALUES (?, ?)", verbindung)
                    .MitText(name).MitText(beschreibung));
            }
        }

        // Nutzer, die Artikel besitzen, aber keinen Login haben (Testpasswort: Test1234!)
        var hash = PasswortHasher.Hashen("Test1234!");
        using (var befehl = new OleDbCommand("SELECT u_id, u_email FROM contact", verbindung))
        using (var leser = befehl.ExecuteReader())
        {
            var fehlend = new List<(int, string)>();
            while (leser.Read())
            {
                fehlend.Add((Convert.ToInt32(leser["u_id"]), leser.Zeichenkette("u_email")));
            }

            leser.Close();
            foreach (var (id, email) in fehlend)
            {
                if (Anzahl(verbindung, "SELECT COUNT(*) FROM [user] WHERE u_id = ?", id) == 0)
                {
                    Datenbank.Ausfuehren(
                        new OleDbCommand("INSERT INTO [user] (u_id, u_email, u_passwd) VALUES (?, ?, ?)", verbindung)
                            .MitZahl(id).MitText(email).MitText(hash));
                }
            }
        }

        // Zusätzliche Testartikel (id, nutzer, name, beschreibung, preis, status, kategorie)
        foreach (var (id, nutzer, name, beschreibung, preis, status, kategorie) in new[]
        {
            (10003, 1, "Der Herr der Ringe", "Taschenbuch, drei Bände", "15 €", "verfügbar", "Buch"),
            (20002, 5, "Monstera Ableger", "Gut bewurzelt, im Topf", "Tausch", "verfügbar", "Pflanzen"),
            (40002, 8, "Gaming-Maus", "Kaum benutzt, mit Kabel", "12 €", "reserviert", "Technik"),
            (50001, 3, "Catan Grundspiel", "Vollständig, Karton leicht eingedrückt", "VB", "verfügbar", "Spiele"),
            (70002, 7, "Vinyl: Queen - Greatest Hits", "Guter Zustand", "25 €", "ausverkauft", "Musik"),
        })
        {
            if (Anzahl(verbindung, "SELECT COUNT(*) FROM item WHERE i_id = ?", id) == 0)
            {
                Datenbank.Ausfuehren(new OleDbCommand(
                    "INSERT INTO item (i_id, u_id, i_photo, i_name, i_desc, i_price, i_date, i_status) VALUES (?, ?, ?, ?, ?, ?, ?, ?)",
                    verbindung)
                    .MitZahl(id).MitZahl(nutzer).MitText("enterpath").MitText(name).MitMemo(beschreibung)
                    .MitText(preis).MitDatum(DateTime.Today).MitText(status));
                Datenbank.Ausfuehren(new OleDbCommand("INSERT INTO itemxcategory (i_id, ca_name) VALUES (?, ?)", verbindung)
                    .MitZahl(id).MitText(kategorie));
            }
        }

        // Fehlende Kategorie-Zuordnungen der Beispielartikel
        foreach (var (id, kategorie) in new[] { (30003, "Spiele"), (70001, "Musik") })
        {
            if (Anzahl(verbindung, "SELECT COUNT(*) FROM itemxcategory WHERE i_id = ?", id) == 0)
            {
                Datenbank.Ausfuehren(new OleDbCommand("INSERT INTO itemxcategory (i_id, ca_name) VALUES (?, ?)", verbindung)
                    .MitZahl(id).MitText(kategorie));
            }
        }

        // Testbilder für Artikel ohne echtes Foto
        var ohneFoto = new List<(int Id, string Name, string Kategorie)>();
        using (var befehl = new OleDbCommand(
            "SELECT i.i_id, i.i_name, x.ca_name FROM item AS i LEFT JOIN itemxcategory AS x ON i.i_id = x.i_id " +
            "WHERE i.i_photo = 'enterpath' OR i.i_photo IS NULL", verbindung))
        using (var leser = befehl.ExecuteReader())
        {
            while (leser.Read())
            {
                ohneFoto.Add((Convert.ToInt32(leser["i_id"]), leser.Zeichenkette("i_name"), leser.Zeichenkette("ca_name")));
            }
        }

        foreach (var (id, name, kategorie) in ohneFoto)
        {
            var datei = $"test_{id}.png";
            TestbildErzeugen(Path.Combine(Konfiguration.FotoOrdner, datei), name, kategorie);
            Datenbank.Ausfuehren(new OleDbCommand("UPDATE item SET i_photo = ? WHERE i_id = ?", verbindung)
                .MitText(datei).MitZahl(id));
        }
    }

    private static int Anzahl(OleDbConnection verbindung, string sql, string wert)
        => Convert.ToInt32(Datenbank.Skalar(new OleDbCommand(sql, verbindung).MitText(wert)));

    private static int Anzahl(OleDbConnection verbindung, string sql, int wert)
        => Convert.ToInt32(Datenbank.Skalar(new OleDbCommand(sql, verbindung).MitZahl(wert)));

    private static void TestbildErzeugen(string pfad, string titel, string kategorie)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(pfad)!);
        var farbe = kategorie switch
        {
            "Buch" => Color.FromArgb(140, 90, 60),
            "DVD" => Color.FromArgb(120, 50, 70),
            "Technik" => Color.FromArgb(50, 90, 140),
            "Pflanzen" => Color.FromArgb(60, 140, 80),
            "Spiele" => Color.FromArgb(170, 110, 30),
            "Musik" => Color.FromArgb(100, 70, 150),
            _ => Color.FromArgb(90, 100, 110),
        };

        using var bild = new Bitmap(400, 300);
        using var g = Graphics.FromImage(bild);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;
        using (var pinsel = new LinearGradientBrush(new Rectangle(0, 0, 400, 300), farbe, ControlPaint.Dark(farbe), 45f))
        {
            g.FillRectangle(pinsel, 0, 0, 400, 300);
        }

        using var schrift = new Font("Segoe UI", 20, FontStyle.Bold);
        using var klein = new Font("Segoe UI", 12);
        var format = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
        g.DrawString(titel, schrift, Brushes.White, new RectangleF(20, 60, 360, 180), format);
        g.DrawString(string.IsNullOrEmpty(kategorie) ? "Testbild" : kategorie + " · Testbild", klein, Brushes.WhiteSmoke,
            new RectangleF(20, 250, 360, 30), format);
        bild.Save(pfad, ImageFormat.Png);
    }
}
