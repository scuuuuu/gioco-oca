using System;
using System.Linq;

public class CGiocatore
{
    public string nome { get; private set; }
    public int posizione { get; set; }
    public int stopTurni { get; set; }// numero di turni da saltare
    public int posizionePrecedente { get; set; } // posizione prima dell'ultimo movimento
    public bool inPrigione { get; set; } = false;
    public EventHandler casellaSpec;// evento per caselle speciali

    public CGiocatore(string nome)
    {
        this.nome = nome;

    }

    public void Avanza(int caselle)
    {
        posizionePrecedente = posizione; // salva la posizione precedente
        posizione += caselle;// muovi avanti
        controllaSpec();// controlla se è una casella speciale
    }

    public void TornaAllaCasella(int casella)
    {
        posizionePrecedente = posizione;// salva la posizione precedente
        posizione = casella;
        controllaSpec();// controlla se è una casella speciale
    }
    private void controllaSpec()
    {
        int[] caselleSpeciali = { 5, 6, 9, 18, 19, 27, 31, 36, 42, 45, 54, 58, 63 };// caselle speciali
        if (caselleSpeciali.Contains(posizione))// se la posizione è una casella speciale
        {
            casellaSpec?.Invoke(this, EventArgs.Empty);// lancia l'evento
        }
    }
    public void SaltaTurni(int numero)
    {
        stopTurni = numero;// imposta i turni da saltare
    }
}
