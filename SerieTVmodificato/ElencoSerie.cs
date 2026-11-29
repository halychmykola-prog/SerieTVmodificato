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
            set { _serie = value; }
        }
        public int Dim
        {
            get { return _dim; }
            set { _dim = value; }
        }

        //COSTRUTTORI
        public ELencoSerie()
        {
            Serie = new SerieTV[10];
            Dim = 0;
        }
    }
    

}
