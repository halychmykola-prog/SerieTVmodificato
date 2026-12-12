using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SerieTVmodificato
{
    internal class Program
    {
        /*
        //RICERCA
        static int ricerca(string nome, SerieTV[] obj, int dim)
        {
            for (int i = 0; i < dim; i++)
            {
                if (obj[i].Nome == nome)
                    return i;
            }
            return -1;
        }
        */

        /*
        //AGGIUNGI
        static void AggiungiSerie(SerieTV[] serie, ref int dim, SerieTV obj)
        {
            serie[dim] = new SerieTV();
            serie[dim].Nome = obj.Nome;
            serie[dim].Episodi = obj.Episodi;
            serie[dim].Voto = obj.Voto;
            dim++;
        }
        */

        /*
        //VISUALIZZA
        static string VisualizzaSerie(SerieTV[] obj, int dim)
        {
            string result = "";
            for (int i = 0; i < dim; i++)
            {
                result += obj[i].ToString() + "\n";
            }
            return result;
        }
        */

        /*
        //MODIFICA
        static void ModificaSerie(SerieTV[] serie, int dim, int pos, SerieTV obj)
        {
            if (pos != -1)
            {
                serie[pos].Nome = obj.Nome;
                serie[pos].Episodi = obj.Episodi;
                serie[pos].Voto = obj.Voto;
            }
        }
        */

        /*
        //ELIMINA
        static void EliminaSerie(SerieTV[] serie, ref int dim, string nome)
        {
            int pos = ricerca(nome, serie, dim);
            if (pos != -1)
            {
                for (int i = pos; i < dim - 1; i++)
                {
                    serie[i] = serie[i + 1];
                }
                dim--;
            }
        }
        */


        static void Main(string[] args)
        {
            //ASEGNNAZIONE VARIABILI

            //SerieTV[] serie = new SerieTV[10];//istanziamento dell'array di oggetti
            

            int scelta;//
            //int n = 0;//variabile per tenere traccia del numero di serie inserite
            ELencoSerie elenco = new ELencoSerie();//istanziamento dell'oggetto elenco serie con dimensione 10
            SerieTV serie_mod = new SerieTV();//istanziamento dell'oggetto per aggiungi e modifica serie

            do
            {
                //menù
                Console.WriteLine("1 - aggiungi serie");
                Console.WriteLine("2 - Visualizza serie");
                Console.WriteLine("3 - modifica serie");
                Console.WriteLine("4 - elimina serie");
                Console.WriteLine("5 - mostra serie con voto massimo");
                Console.WriteLine("6 - mostra media dei voti");
                Console.WriteLine("7 - interfaccia grafica");
                Console.WriteLine("0 -USCITA\n");
                Console.WriteLine("INSERISCI LA SCELTA:");
                scelta = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine();
                switch (scelta)
                {
                    case 1://aggiungi serie

                        //parte inserimento dati
                        Console.WriteLine("inserisci il nome della serie");
                        serie_mod.Nome = Console.ReadLine();
                        Console.WriteLine("inserisci il numero di episodi");
                        serie_mod.Episodi = Convert.ToInt32(Console.ReadLine());
                        Console.WriteLine("inserisci il il voto di serie");
                        serie_mod.Voto = Convert.ToInt32(Console.ReadLine());

                        //func
                        elenco.AggiungiSerie(serie_mod);
                        Console.WriteLine("");
                        break;

                    case 2://visualizza serie
                        Console.WriteLine(elenco.VisualizzaSerie());
                        break;

                    case 3://modifica serie
                           //parte ricerca 

                        //parte inserimento dati nuovi
                        Console.WriteLine("INSERISCI I DATI NUOVI\n");
                        Console.WriteLine("inserisci il nome nuovo");
                        serie_mod.Nome = Console.ReadLine();
                        Console.WriteLine("inserisci la quantita di episodi nuova");
                        serie_mod.Episodi = Convert.ToInt32(Console.ReadLine());
                        Console.WriteLine("inserisci il voto nuovo");
                        serie_mod.Voto = Convert.ToInt32(Console.ReadLine());

                        //func
                        Console.WriteLine("inserisci nome della serie da modificare");
                        string nome_mod = Console.ReadLine();
                        elenco.ModificaSerie(nome_mod, serie_mod);
                        Console.WriteLine("inserisci nome della serie da modificare");
                        break;
                        
                    case 4://elimina serie
                        Console.WriteLine("inserisci il nome della serie che vorrei eliminare");

                        //parte eliminazione
                        elenco.EliminaSerie(Console.ReadLine());
                        

                        break;

                    case 5://mostrare serie con voto massimo
                        //parte ricerca

                        int result = elenco.SerieVotoMax();
                        Console.WriteLine("Voto massimo: " + result);

                        break;

                    case 6://mostrare media dei voti
                        //parte ricerca

                        float media = elenco.MediaVoti();
                        Console.WriteLine("Media dei voti: " + media);

                        break;

                    case 7://interfaccia grafica

                        Form2 form = new Form2();
                        Application.Run(form);

                        break;


                }
            }
            while (scelta != 0);//uscita con zero
        }
    }
}