using System;
using System.Drawing;
using System.Windows.Forms;

namespace gioco_oca
{
    public partial class Form1 : Form
    {
        Random random;
        CGiocatore giocatore1;
        CGiocatore giocatore2;
        int turno = 1;
        private Color coloreGiocatore1 = Color.Red;
        private Color coloreGiocatore2 = Color.Blue;

        public Form1(CGiocatore giocatore1, CGiocatore giocatore2)
        {
            this.giocatore1 = giocatore1;
            this.giocatore2 = giocatore2;

            giocatore1.casellaSpec += OnSpeciale;//metto in ascotlo
            giocatore2.casellaSpec += OnSpeciale;

            InitializeComponent();
            SetDgv();//setto il dgv
            AggiornaPosizioniIniziali();//imposto le posizioni
            EvidenziaCelleSpeciali();//metto le img nelle celle spec

            random = new Random(Environment.TickCount);
            AggiornaVisualizzazioneGiocatori();//aggiorno la visualizzazione
        }
        private void SetDgv()
        {
            int dim = 60;
            int colonne = 9;
            int righe = 7;

            dgv_tabellone.Rows.Clear();
            dgv_tabellone.Columns.Clear();
            dgv_tabellone.Width = dim * colonne + 3;
            dgv_tabellone.Height = dim * righe + 3;
            dgv_tabellone.DefaultCellStyle.SelectionBackColor = Color.LightBlue;
            dgv_tabellone.DefaultCellStyle.SelectionForeColor = dgv_tabellone.DefaultCellStyle.ForeColor;
            dgv_tabellone.ColumnHeadersVisible = false;
            dgv_tabellone.RowHeadersVisible = false;
            dgv_tabellone.ScrollBars = ScrollBars.None;
            dgv_tabellone.AllowUserToAddRows = false;
            dgv_tabellone.AllowUserToResizeRows = false;
            dgv_tabellone.AllowUserToResizeColumns = false;
            dgv_tabellone.ReadOnly = true;
            dgv_tabellone.ClearSelection();
            dgv_tabellone.Enabled = false;

            for (int x = 0; x < colonne; x++)//aggiungo le colonne
            {
                dgv_tabellone.Columns.Add("", "");
                dgv_tabellone.Columns[x].Width = dim;
            }

            for (int y = 0; y < righe; y++)//aggiungo le righe
            {
                dgv_tabellone.Rows.Add();
                dgv_tabellone.Rows[y].Height = dim;
            }

            int casella = 1;//imposto i numeri delle caselle
            for (int y = 0; y < righe; y++)
            {
                for (int x = 0; x < colonne; x++)
                {
                    var cella = dgv_tabellone[x, y];//prendo la cella
                    if (casella <= 63)
                    {
                        cella.Value = casella.ToString();//imposto il numero
                        cella.Style.BackColor = Color.LightBlue;//imposto il colore di sfondo
                    }
                    else
                    {
                        cella.Value = "";
                        cella.Style.BackColor = Color.Gray;
                    }

                    cella.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;//centro il testo
                    cella.Style.Font = new Font("Arial", 14, FontStyle.Bold);//imposto il font
                    casella++;
                }
            }
        }

        private void EvidenziaCelleSpeciali()
        {
            for (int y = 0; y < dgv_tabellone.RowCount; y++)
            {
                for (int x = 0; x < dgv_tabellone.ColumnCount; x++)
                {
                    var cell = dgv_tabellone[x, y];//prendo la cella

                    if (cell.Value != null && int.TryParse(cell.Value.ToString(), out int numero))
                    {
                        cell.Style.BackColor = Color.LightBlue;

                        if (numero == 63)//casella arrivo
                        {
                            ApplyImageCell(x, y, Properties.Resources.arrivo);
                        }
                        else if (numero == 5 || (numero % 9 == 0 && numero != 63))//casella oca
                        {
                            ApplyImageCell(x, y, Properties.Resources.oca);
                        }
                        else if (numero == 6)
                        {
                            ApplyImageCell(x, y, Properties.Resources.ponte);//casella ponte
                        }
                        else if (numero == 19)
                        {
                            ApplyImageCell(x, y, Properties.Resources.casa);//casella casa
                        }
                        else if (numero == 31)
                        {
                            ApplyImageCell(x, y, Properties.Resources.prigione);//casella prigione
                        }
                        else if (numero == 42)
                        {
                            ApplyImageCell(x, y, Properties.Resources.labirinto);//casella labirinto
                        }
                        else if (numero == 58)
                        {
                            ApplyImageCell(x, y, Properties.Resources.scheletro);//casella scheletro
                        }

                        cell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;//centro il testo
                    }
                }
            }
        }
        private void ApplyImageCell(int x, int y, Image img)
        {
            var imgCell = new DataGridViewImageCell();//creo la cella immagine del gdv
            imgCell.Value = img;//imposto l'immagine
            imgCell.ImageLayout = DataGridViewImageCellLayout.Zoom;//imposto lo zoom
            imgCell.Style.BackColor = Color.LightBlue;
            dgv_tabellone[x, y] = imgCell;//metto la cella nel dgv 
        }
        private Point GetCoordinateDaPosizione(int posizione)
        {
            if (posizione <= 0 || posizione > 63)
            {
                return new Point(-1, -1);
            }

            int index = posizione - 1;//perche righe e colonne partono da 0
            int riga = index / 9;//calcolo la riga
            int colonna = index % 9;//calcolo la colonna
            return new Point(colonna, riga);//ritorno le coordinate
        }
        private void AggiornaPosizioniIniziali()
        {
            giocatore1.posizione = 0;
            giocatore1.posizionePrecedente = 0;
            giocatore2.posizione = 0;
            giocatore2.posizionePrecedente = 0;
        }
        private void AggiornaVisualizzazioneGiocatori()
        {
            AggiornaColoreCella(giocatore1.posizione);//aggiorno il colore della cella del giocatore 1
            AggiornaColoreCella(giocatore2.posizione);//aggiorno il colore della cella del giocatore 2
            lbl_giocatore1.Text = $"{giocatore1.nome}: Casella {giocatore1.posizione}";
            lbl_giocatore2.Text = $"{giocatore2.nome}: Casella {giocatore2.posizione}";
        }

        private void AggiornaColoreCella(int posizione)
        {
            Point coord = GetCoordinateDaPosizione(posizione);//prendo le coordinate
            if (coord.X < 0 || coord.Y < 0)
            {
                return;
            }

            var cell = dgv_tabellone[coord.X, coord.Y];//prendo la cella

            if (giocatore1.posizione == posizione && giocatore2.posizione == posizione)//se sono entrambi nella stessa casella
            {
                cell.Style.BackColor = Color.Purple;
            }
            else if (giocatore1.posizione == posizione)//se e solo il giocatore 1 è in quella casella
            {
                cell.Style.BackColor = coloreGiocatore1;
            }
            else if (giocatore2.posizione == posizione)//se e solo il giocatore 2 è in quella casella
            {
                cell.Style.BackColor = coloreGiocatore2;
            }
            else
            {
                cell.Style.BackColor = Color.LightBlue;//se non c'è nessuno
            }
        }
        private void MostraDado(PictureBox pic, int valore)//metodo per mostrare il dado
        {
            pic.SizeMode = PictureBoxSizeMode.StretchImage;//imposto lo stretch dell'immagine

            if (valore == 1)
            {
                pic.BackgroundImage = Properties.Resources.Dado1;
            }
            else if (valore == 2)
            {
                pic.BackgroundImage = Properties.Resources.Dado2;
            }
            else if (valore == 3)
            {
                pic.BackgroundImage = Properties.Resources.Dado3;
            }
            else if (valore == 4)
            {
                pic.BackgroundImage = Properties.Resources.Dado4;
            }
            else if (valore == 5)
            {
                pic.BackgroundImage = Properties.Resources.Dado5;
            }
            else if (valore == 6)
            {
                pic.BackgroundImage = Properties.Resources.Dado6;
            }
        }
        private void btn_tiraDa_Click(object sender, EventArgs e)
        {
            int dado1 = random.Next(1, 7);//genero un numero casuale tra 1 e 6
            int dado2 = random.Next(1, 7);
            int somma = dado1 + dado2;//calcolo la somma dei due dadi

            MostraDado(pct_dado, dado1);//mostro i dadi
            MostraDado(pct_dado2, dado2);

            if (turno == 1)//se è il turno del giocatore 1
            {
                MuoviGiocatore(giocatore1, somma);//muovo il giocatore 1
                turno = 2;//cambio turno
                lbl_turno.Text = $"Turno di: {giocatore2.nome}";
                lbl_turno.ForeColor = coloreGiocatore2;
            }
            else//se è il turno del giocatore 2 contrario
            {
                MuoviGiocatore(giocatore2, somma);
                turno = 1;
                lbl_turno.Text = $"Turno di: {giocatore1.nome}";
                lbl_turno.ForeColor = coloreGiocatore1;
            }

            AggiornaVisualizzazioneGiocatori();//aggiorno la visualizzazione dei giocatori
            ControllaVittoria();//controllo se qualcuno ha vinto
        }

        private void ApplicaRimbalzo(CGiocatore g)//funzione per muovere il giocatore
        {
            if (g.posizione > 63)//se supera la casella 63
            {
                int eccesso = g.posizione - 63;//calcolo l'eccesso
                g.posizione = 63 - eccesso;//rimbalzo indietro
            }
        }

        private void MuoviGiocatore(CGiocatore giocatore, int passi)//funzione per muovere il giocatore
        {
            if (giocatore.inPrigione)
            {
                MessageBox.Show($"{giocatore.nome} è in prigione e non può muoversi finché l'altro non arriva", "Prigione");
                return;
            }

            if (giocatore.stopTurni > 0)//se deve saltare il turno
            {
                giocatore.stopTurni--;//decremento i turni da saltare
                MessageBox.Show($"{giocatore.nome} salta questo turno! ({giocatore.stopTurni} turni rimanenti)", "Salta Turno");
                return;
            }

            int posizionePrecedente = giocatore.posizione;//salvo la posizione precedente
            giocatore.Avanza(passi);//muovo il giocatore
            ApplicaRimbalzo(giocatore);//applico il moveminto se necessario

            if (posizionePrecedente > 0 && posizionePrecedente != giocatore.posizione)//pulisco la cella precedente
            {
                PulisciCella(posizionePrecedente, giocatore);
            }

            bool continua = true;
            while (continua)//ciclo per gestire le caselle speciali
            {
                continua = false;
                CGiocatore avversario;//dichiaro l'avversario
                if (giocatore == giocatore1)//se il giocatore è il giocatore 1
                {
                    avversario = giocatore2;//l'avversario è il giocatore 2
                }
                else
                {
                    avversario = giocatore1;
                }

                if (giocatore.posizione > 0 && giocatore.posizione == avversario.posizione)//se i due giocatori sono nella stessa casella
                {
                    if (avversario.inPrigione)
                    {
                        avversario.inPrigione = false;
                        avversario.stopTurni = 0;
                        MessageBox.Show($"{giocatore.nome} ha liberato {avversario.nome} dalla prigione!");//libero l'avversario dalla prigione
                    }
                    else
                    {
                        int vecchia = avversario.posizionePrecedente;//salvo la vecchia posizione dell'avversario
                        PulisciCella(avversario.posizione, avversario);//pulisco la cella attuale dell'avversario
                        avversario.posizione = vecchia;//riporto l'avversario alla vecchia posizione
                        MessageBox.Show($"{giocatore.nome} ha mandato {avversario.nome} alla casella {vecchia}!", "Colpo Fortunato");
                        continua = true;//devo ricontrollare le caselle speciali
                    }
                }
                int pos = giocatore.posizione;//prendo la posizione del giocatore

                if (pos <= 0)
                {
                    break;
                }
                if (pos == 5 || pos == 6 || pos == 9 || pos == 18 || pos == 19 || pos == 27 || pos == 31 || pos == 36 || pos == 42 || pos == 45 || pos == 54 || pos == 58)//se è una casella speciale
                {
                    giocatore.casellaSpec?.Invoke(giocatore, EventArgs.Empty);//invoco l'evento della casella speciale
                    if (pos == 5 || pos == 6 || pos == 9 || pos == 18 || pos == 27 || pos == 36 || pos == 45 || pos == 54)//se è una casella che fa avanzare
                    {
                        continua = true;//devo ricontrollare le caselle speciali
                    }
                }
            }
        }

        private void OnSpeciale(object sender, EventArgs e)
        {
            CGiocatore g = sender as CGiocatore;//prendo il giocatore che ha invocato l'evento

            if (g != null)
            {
                int pos = g.posizione;//prendo la posizione del giocatore

                if (pos == 5 || (pos%9==0 && pos!= 63))//casella oca
                {
                    MessageBox.Show($"{g.nome} è sulla casella dell'Oca! Avanza di nuovo lo stesso numero di caselle", "Oca");
                    g.Avanza(g.posizione - g.posizionePrecedente);//avanza di nuovo lo stesso numero di caselle
                    ApplicaRimbalzo(g);//lo facio muovere
                }
                else if (pos == 6)
                {
                    MessageBox.Show($"{g.nome} è sul Ponte! Avanza di nuovo lo stesso numero di caselle", "Ponte");
                    g.Avanza(g.posizione - g.posizionePrecedente);//avanza di nuovo lo stesso numero di caselle
                    ApplicaRimbalzo(g);
                }
                else if (pos == 19)
                {
                    g.SaltaTurni(3);
                    MessageBox.Show($"{g.nome} è sulla Casa! Salta 3 turni", "Casa");//salta 3 turni
                }
                else if (pos == 31)
                {
                    g.inPrigione = true;
                    MessageBox.Show($"{g.nome} è in Prigione! Rimarrà fermo finché l'altro non arriva", "Prigione");
                }
                else if (pos == 42)
                {
                    PulisciCella(g.posizione, g);//pulisco la cella attuale
                    g.TornaAllaCasella(39);
                    MessageBox.Show($"{g.nome} è nel Labirinto! Torna alla casella 39", "Labirinto");
                    ApplicaRimbalzo(g);
                }
                else if (pos == 58)
                {
                    PulisciCella(g.posizione, g);//pulisco la cella attuale
                    g.TornaAllaCasella(1);
                    MessageBox.Show($"{g.nome} è sullo Scheletro! Torna alla casella 1", "Scheletro");
                    ApplicaRimbalzo(g);
                }

                AggiornaVisualizzazioneGiocatori();//aggiorno la visualizzazione
            }
        }
        private void PulisciCella(int posizione, CGiocatore giocatoreDaEscludere)
        {
            Point coord = GetCoordinateDaPosizione(posizione);//prendo le coordinate

            if (coord.X < 0 || coord.Y < 0)
            {
                return;
            }

            var cella = dgv_tabellone[coord.X, coord.Y];//prendo la cella

            if (giocatore1.posizione == posizione && giocatore1 != giocatoreDaEscludere)//se e solo il giocatore 1 è in quella casella
            {
                cella.Style.BackColor = coloreGiocatore1;//imposto il colore del giocatore 1
            }
            else if (giocatore2.posizione == posizione && giocatore2 != giocatoreDaEscludere)//se e solo il giocatore 2 è in quella casella
            {
                cella.Style.BackColor = coloreGiocatore2;
            }
            else
            {
                cella.Style.BackColor = Color.LightBlue;
            }
        }
        private void ControllaVittoria()//controllo se qualcuno ha vinto
        {
            if (giocatore1.posizione == 63)
            {
                MessageBox.Show($"{giocatore1.nome} ha vinto!", "Vittoria", MessageBoxButtons.OK);
                btn_tiraDa.Enabled = false;
            }
            else if (giocatore2.posizione == 63)
            {
                MessageBox.Show($"{giocatore2.nome} ha vinto!", "Vittoria", MessageBoxButtons.OK);
                btn_tiraDa.Enabled = false;
            }
        }
    }
}
