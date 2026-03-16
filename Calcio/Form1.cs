using System;
using System.IO;
using System.Windows.Forms;

namespace Calcio
{
    public partial class Form1 : Form
    {
        // Definire il percorso del file di database
        string path = "partite.txt";

        struct Partita
        {
            public string casa;
            public string ospite;
            public int golCasa;
            public int golOspite;

            public Partita(string c, string o, int gc, int go)
            {
                casa = c;
                ospite = o;
                golCasa = gc;
                golOspite = go;
            }
        }

        public Form1()
        {
            InitializeComponent();
            // Caricare i dati nella ListBox all'avvio dell'applicazione
            CaricaDati();
        }

        // Leggere il file e popolare la ListBox con tutte le partite
        private void CaricaDati()
        {
            listBox1.Items.Clear();
            if (File.Exists(path))
            {
                using (StreamReader sr = new StreamReader(path))
                {
                    string riga;
                    while ((riga = sr.ReadLine()) != null)
                    {
                        string[] dati = riga.Split(';');
                        if (dati.Length == 4)
                        {
                            listBox1.Items.Add($"{dati[0]} {dati[2]} - {dati[3]} {dati[1]}");
                        }
                    }
                }
            }
        }

        // Validazione e salvataggio
        private void btnSalva_Click(object sender, EventArgs e)
        {
            // Verificare che tutti i campi siano compilati
            if (string.IsNullOrWhiteSpace(txtCasa.Text) || string.IsNullOrWhiteSpace(txtOspiti.Text) ||
                string.IsNullOrWhiteSpace(txtGoalCasa.Text) || string.IsNullOrWhiteSpace(txtGoalOspiti.Text))
            {
                MessageBox.Show("Errore: compila tutti i campi");
                return;
            }

            // Impedire l'inserimento di nomi uguali per le due squadre
            if (txtCasa.Text.Trim().Equals(txtOspiti.Text.Trim(), StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Errore: Nomi delle squadre uguali");
                return;
            }
            // Estrarre i numeri
            int.TryParse(txtGoalCasa.Text, out int gc);
            int.TryParse(txtGoalOspiti.Text, out int go);

            // controllo dei goal
            if (gc < 0 || go < 0)
            {
                MessageBox.Show("Inserire dei numeri validi per i goal");
                return;
            }

            // Scrivere i dati validati sul file txt
            using (StreamWriter sw = new StreamWriter(path, true))
            {
                sw.WriteLine($"{txtCasa.Text.Trim()};{txtOspiti.Text.Trim()};{gc};{go}");
            }

            // Aggiornare l'interfaccia e pulire i campi di testo
            CaricaDati();
            txtCasa.Clear(); txtOspiti.Clear(); txtGoalCasa.Clear(); txtGoalOspiti.Clear();
        }

        // Statistiche del campionato
        private void btnStatistica_Click(object sender, EventArgs e)
        {
            if (!File.Exists(path)) return;

            int totaleGol = 0;
            int maxGolPartita = -1;
            string partitaSpettacolare = "";

            // Variabili per trovare la squadra con più goal
            string migliorAttacco = "";
            int maxGolSquadra = -1;

            using (StreamReader sr = new StreamReader(path))
            {
                string riga;
                while ((riga = sr.ReadLine()) != null)
                {
                    string[] d = riga.Split(';');
                    string casa = d[0]; string ospite = d[1];
                    int gCasa = int.Parse(d[2]); int gOspite = int.Parse(d[3]);

                    // Calcolare il numero totale di gol nel campionato
                    totaleGol += (gCasa + gOspite);

                    // Individuare la partita con più gol complessivi
                    if ((gCasa + gOspite) > maxGolPartita)
                    {
                        maxGolPartita = gCasa + gOspite;
                        partitaSpettacolare = $"{casa} - {ospite} ({maxGolPartita} gol)";
                    }
                }
            }

            // Visualizzare i risultati tramite MessageBox
            MessageBox.Show($"Statistiche Campionato:\n\n" +
                            $"- Gol totali segnati: {totaleGol}\n" +
                            $"- Partita con più gol: {partitaSpettacolare}", "Report Statistiche");
        }

        // Ricerca avanzata
        private void btnCerca_Click(object sender, EventArgs e)
        {
            // Rilevare il testo da cercare e rimuovere spazi inutili
            string squadra = txtCerca.Text.Trim();

            // Gestire il caso in cui il campo di ricerca sia vuoto
            if (string.IsNullOrEmpty(squadra))
            {
                CaricaDati(); // Richiamare la funzione per mostrare l'elenco completo
                return;
            }

            // Svuotare la ListBox per visualizzare solo i nuovi risultati della ricerca
            listBox1.Items.Clear();

            // Verificare l'esistenza del file prima di tentare l'apertura
            if (File.Exists(path))
            {
                // Aprire il file in modalità lettura
                using (StreamReader sr = new StreamReader(path))
                {
                    string riga;
                    // Leggere il file riga per riga fino alla fine
                    while ((riga = sr.ReadLine()) != null)
                    {
                        // Dividere la riga corrente nei 4 campi previsti
                        string[] d = riga.Split(';');

                        // Procedere solo se la riga contiene tutti i dati necessari
                        if (d.Length == 4)
                        {
                            string casa = d[0];
                            string ospite = d[1];
                            string golC = d[2];
                            string golO = d[3];

                            // Verificare se la squadra cercata corrisponde
                            if (casa.Equals(squadra, StringComparison.OrdinalIgnoreCase) ||
                                ospite.Equals(squadra, StringComparison.OrdinalIgnoreCase))
                            {
                                // Aggiungere il risultato trovato alla ListBox
                                listBox1.Items.Add($"{casa} {golC} - {golO} {ospite} (Trovata)");
                            }
                        }
                    }
                }
            }
            // Nessun risultato
            if (listBox1.Items.Count == 0)
            {
                MessageBox.Show("Nessuna partita trovata per la squadra indicata.", "Esito Ricerca");
            }
        }

        // Filtri di input
        private void Squadra_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Impedire l'inserimento di numeri nei nomi delle squadre
            if (char.IsDigit(e.KeyChar)) e.Handled = true;
        }

        private void Gol_KeyDown(object sender, KeyEventArgs e)
        {
            // Consentire solo tasti numerici e di controllo
            bool isNumber = (e.KeyCode >= Keys.D0 && e.KeyCode <= Keys.D9) || (e.KeyCode >= Keys.NumPad0 && e.KeyCode <= Keys.NumPad9);
            bool isControl = (e.KeyCode == Keys.Back || e.KeyCode == Keys.Delete);
            if (!isNumber && !isControl) e.SuppressKeyPress = true;
        }
    }
}