using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SerieTVmodificato
{
    internal class ELencoSerie
    {
        //ATTRIBUTI
        private SerieTV[] _serie;
        private int _dim;




        //PROPRIETA
        public SerieTV[] Serie
        {
            get { return _serie; }
        }

        public int Dim
        {
            get { return _dim; }

            /* can be better with private set*/
            set
            {
                if (value >= 0 && value <= 10)
                    _dim = value;
                else
                    throw new Exception("valore non consentito");
            }
        }

        //COSTRUTTORI
        public ELencoSerie()
        {
            _serie = new SerieTV[10];
            Dim = 0;
        }

        public ELencoSerie(int dim)
        {
            _serie = new SerieTV[dim];
            Dim = dim;
        }

        //METODI

        //AGGIUNGI USANDO OGGETTO PRONTO
        public void AggiungiSerie(SerieTV obj)
        {
            if (_dim < _serie.Length)
            {
                _serie[_dim] = obj;
                _dim++;
            }
            else
            {
                throw new Exception("Elenco pieno");
            }
        }


        //RICERCA USANDO NOME
        public int RicercaSerie(string nome)
        {
            int result = -1;
            for (int i = 0; i < _dim; i++)
            {
                if (_serie[i].Nome == nome)
                {
                    result = i;
                }
            }
            return result;
        }

        //RICERCA USANDO PARAMETRI DELL'OGGETTO
        public void AggiungiSerie(string nome, int episodi, int voto)
        {

            if (_dim < _serie.Length)
            {
                _serie[_dim] = new SerieTV(nome, episodi, voto);
                _dim++;
            }
            else
            {
                throw new Exception("Elenco pieno");
            }
        }

        public string VisualizzaSerie()
        {
            string result = "";
            for (int i = 0; i < _dim; i++)
            {
                result += _serie[i].ToString() + "\n";
            }
            return result;
        }

        public bool ModificaSerie(string nome, SerieTV obj)
        {
            bool res = false;
            int pos = RicercaSerie(nome);//con nome cerco la posizione della serie da modificare

            if (pos != -1)
            {
                //modifica usando oggetto obj passato come parametro
                _serie[pos] = obj;
                res = true;
            }
            return res; 
           
        }

        public bool EliminaSerie(string nome)
        {
            bool res = false;
            //ricerca la posizione della serie da eliminare
            int pos = RicercaSerie(nome);

            if (pos != -1)
            {
                //partendo dalla posizione della serie da eliminare, sposto tutte le serie successive di una posizione indietro
                for (int i = pos; i < _dim - 1; i++)
                {
                    _serie[i] = _serie[i + 1];
                }
                _dim--;
                res = true;
            }

            return res;
        }

        //RICERCA DELLA SERIE CON IL VOTO PIU' ALTO
        public int SerieVotoMax()
        {
            int max = 0;//default prima serie con voto massimo
            for (int i = 1; i < _dim; i++)
            {
                if (_serie[i].Voto > _serie[max].Voto)
                {
                    max = i;
                }
            }
            return _serie[max].Voto;
        }

        //--------------------CERCO MEDIA-------------------------\\
        public float MediaVoti()
        {
            if (_dim == 0)
            {
                return 0;
            }
            else
            {
                float somma = 0;
                for (int i = 0; i < _dim; i++)
                {
                    somma += _serie[i].Voto;
                }
                return somma / _dim;

            }


        }

        //TO_STRING
        public override string ToString()
        {
            string result = "";
            for (int i = 0; i < _dim; i++)
            {
                result += _serie[i].ToString() + "\n";
            }
            return result;



        }


    }
}
