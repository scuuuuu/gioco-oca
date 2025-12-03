using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace gioco_oca
{
    public partial class FAccesso : Form
    {
        public FAccesso()
        {
            InitializeComponent();
        }
        private void btn_gioca_Click_1(object sender, EventArgs e)
        {
            string giocatore1 = txt_giocatore1.Text.Trim();
            string giocatore2 = txt_giocatore2.Text.Trim();
            if (string.IsNullOrEmpty(giocatore1) || string.IsNullOrEmpty(giocatore2))
            {
                MessageBox.Show("Inserire i nomi di entrambi i giocatori.", "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            CGiocatore g1 = new CGiocatore(giocatore1);
            CGiocatore g2 = new CGiocatore(giocatore2);
            using (Form1 giocoForm = new Form1(g1, g2))
            {
                this.Hide();
                giocoForm.ShowDialog();
                this.Show();
            }
        }
    }
}
