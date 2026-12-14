using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SerieTVmodificato
{
    public partial class Form2 : Form
    {
        ELencoSerie elenco = new ELencoSerie();
        public Form2()
        {
            InitializeComponent();
            OutputElement.Items.Clear();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            AggiungiButton.Enabled = true;
            VisualizzaButton.Enabled = false;
            ModificaButton.Enabled = false;
            CancellaButton.Enabled = false;
            VotoMaxButton.Enabled = false;
            MediaVotiButton.Enabled = false;

        }



        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {
           
        }

        private void AggiungiButton_Click(object sender, EventArgs e)
        {
            SerieTV help = new SerieTV();

            help.Nome = textBoxNome.Text;
            help.Episodi = Convert.ToInt32(textBoxEpisodi.Text);
            help.Voto = Convert.ToInt32(textBoxVoto.Text);

            VisualizzaButton.Enabled = true;
            ModificaButton.Enabled = true;
            CancellaButton.Enabled = true;
            VotoMaxButton.Enabled = true;
            MediaVotiButton.Enabled = true;

            elenco.AggiungiSerie(help);
            OutputElement.Items.Add("Hai aggiunto una nuova serie.\n");

        }

        private void VisualizzaButton_Click(object sender, EventArgs e)
        {
            string text_help = elenco.VisualizzaSerie();
            OutputElement.Items.Add(text_help);

        }

        private void ModificaButton_Click(object sender, EventArgs e)
        {
            string nome_modifica = textBoxMod.Text;


            SerieTV help = new SerieTV();
            help.Nome = textBoxNome.Text;
            help.Episodi = Convert.ToInt32(textBoxEpisodi.Text);
            help.Voto = Convert.ToInt32(textBoxVoto.Text);

            bool modified = elenco.ModificaSerie(nome_modifica, help);

            if (!modified)
            {
                OutputElement.Items.Add("Serie non trovata.\n");
            }
            else
            {
                OutputElement.Items.Add("Serie modificata con successo.\n");
            }

        }

        private void CancellaButton_Click(object sender, EventArgs e)
        {
            string nome = textBoxCanc.Text;
            bool deleted = elenco.EliminaSerie(nome);
            if (deleted)
            {
                OutputElement.Items.Add("Serie eliminata con successo.\n");
            }
            else
            {
                OutputElement.Items.Add("Serie non trovata.\n");
            }
        }

        private void VotoMaxButton_Click(object sender, EventArgs e)
        {
            if (elenco.Dim > 0)
            {
                int max = elenco.SerieVotoMax();
                OutputElement.Items.Add("Voto massimo: " + max + "\n");
            }
            else
            {
                OutputElement.Items.Add("Nessuna serie presente.\n");
            }
        }

        private void MediaVotiButton_Click(object sender, EventArgs e)
        {
            if (elenco.Dim > 0)
            {
                float media = elenco.MediaVoti();
                OutputElement.Items.Add("Media dei voti: " + media.ToString("F2") + "\n");
            }
            else
            {
                OutputElement.Items.Add("Nessuna serie presente.\n");
            }
        }

        private void ClearButton_Click(object sender, EventArgs e)
        {
            OutputElement.Items.Clear();

        }
    }
}
