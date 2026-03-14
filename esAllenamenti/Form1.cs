using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace esAllenamenti
{
    public partial class Form1 : Form
    {
        struct Allenamento
        {
            public int Durata;
            public attività Att;
            public string Luogo;
            public Allenamento(string luogo, attività att, int durata)
            {
                Luogo = luogo;
                Att = att;
                Durata = durata;
            }
        }
        public enum attività
        {
            Corsa,
            Pesi,
            Nuoto
        }
        int durata,i = 0;
        attività att;
        string luogo;
        Allenamento[] all = new Allenamento[10];
        public Form1()
        {
            InitializeComponent();
            LeggiFile();
            cmb_tipo.DataSource = Enum.GetValues(typeof(attività));
        }
        private void txt_luogo_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }
        private void txt_durata_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar))
            {
                e.Handled = true; 
            }
        }
        private void btn_aggiugi_Click(object sender, EventArgs e)
        { 
            luogo = txt_luogo.Text;
            if (lst_allenamenti.Items.Count>= 10)
            {
                MessageBox.Show("Errore, ci sono troppi allenamenti");
                return;
            }
            if (durata == -1)
            {
                MessageBox.Show("Inserimento terminato");
                return;
            }
            if (cmb_tipo.SelectedItem == null)
            {
                MessageBox.Show("Errore, inserisci un valore valido per attività");
                return;
            }
            if (i >= 5)
            {
                MessageBox.Show("Hai raggiunto il numero massimo di allenamenti");
                return;
            }
            att = (attività)cmb_tipo.SelectedItem;
            if (luogo == "" || !int.TryParse(txt_durata.Text, out durata) || durata <= 0 || durata > 420)
            {
                MessageBox.Show("Errore, inserisci dei valori validi");
                return;
            }
            Allenamento a = new Allenamento(luogo,att, durata);
            all[i] = a;
            i++;
            lst_allenamenti.Items.Add("Attività : " + att +" , Luogo : " + luogo + " , Durata : " + durata + " min");
            ScriviFile();
        }

        private void btn_numall_Click(object sender, EventArgs e)
        {
            int nuoto = 0, corsa = 0, pesi = 0;
            if (i ==0)
            {
                MessageBox.Show("Errore, inserisci almeno un allenamento");
                return;
            }
            for (int j = 0; j < lst_allenamenti.Items.Count; j++)
            {
                if (all[j].Att == attività.Nuoto)
                {
                    nuoto++;
                }
                else if (all[j].Att == attività.Corsa)
                {
                    corsa++;
                }
                else
                {
                    pesi++;
                }
            }

            MessageBox.Show("Corsa : " + corsa + " , Pesi : " + pesi + " , Nuoto : " + nuoto);
        }
        private void btn_durataall_Click(object sender, EventArgs e)
        {
            if (i == 0)
            {
                MessageBox.Show("Errore, inserisci almeno un allenamento");
                return;
            }
            int nuoto = 0, corsa = 0, pesi = 0;
            for (int r = 0; r < lst_allenamenti.Items.Count; r++)
            {
                switch (all[r].Att)
                {
                    case attività.Nuoto:
                        if (nuoto < all[r].Durata)
                        {
                            nuoto = all[r].Durata;
                        }
                        break;
                    case attività.Pesi:
                        if (pesi < all[r].Durata)
                        {
                            pesi = all[r].Durata;
                        }
                        break;
                    case attività.Corsa:
                        if (corsa < all[r].Durata)
                        {
                            corsa = all[r].Durata;
                        }
                        break;
                }

            }
            MessageBox.Show("Corsa : " + corsa + " minuti , Pesi : " + pesi + " minuti , Nuoto : " + nuoto + " minuti");
        }


        private void btn_luoghiall_Click(object sender, EventArgs e)
        {
            string luoghi = "";
            for (int r = 0; r < lst_allenamenti.Items.Count; r++)
            {
                if (all[r].Durata > 40)
                {
                    luoghi += all[r].Luogo + "\n";
                }
            }
            MessageBox.Show("I luoghi nel quale hai fatto un allenamento di più di 40 minuti  sono:\n" + luoghi);
        }
        private void btn_verifica_Click(object sender, EventArgs e)
        {
            for (int r = 0; r < lst_allenamenti.Items.Count; r++)
            {
                if (all[r].Att == all[r+1].Att)
                {
                    if (all[r+1].Att == all[r + 2].Att)
                    {
                        MessageBox.Show("Gli allenamenti che si trovano alla " + r + " ," + r + 1 + " e " + r + 2 + " sono dello stesso tipo");
                        return;
                    }
                }
            }
            MessageBox.Show("Non ci sono 3 allenmenti dello stesso tipo");
        }
        private void LeggiFile()
        {
            if (!File.Exists("allenamenti_input.txt"))
                return;

            string[] righe = File.ReadAllLines("allenamenti_input.txt");

            foreach (string riga in righe)
            {
                if (i >= 5)
                    break;
                string[] dati = riga.Split(';');
                int durataFile = int.Parse(dati[0]);
                attività attFile = (attività)Enum.Parse(typeof(attività), dati[1]);
                string luogoFile = dati[2];
                all[i] = new Allenamento(luogoFile, attFile, durataFile);
                lst_allenamenti.Items.Add("Attività : " + attFile +
                                          " , Luogo : " + luogoFile +
                                          " , Durata : " + durataFile + " min");
                i++;
            }
        }
        private void ScriviFile()
        {
            StreamWriter sw = new StreamWriter("allenamenti_input.txt");
            for (int j = 0; j < i; j++)
            {
                sw.WriteLine(all[j].Durata + ";" + all[j].Att + ";" + all[j].Luogo);
            }
            sw.Close();

        }
    }
}
