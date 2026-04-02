using System;
using System.Drawing;

namespace AppNuvemMobile.Models
{
    public class RegistroProducao
    {

        public int id { get; set; }
        public int maquina_id { get; set; }
        public int pecas_boas { get; set; }
        public int pecas_defeituosas { get; set; }
        public string status { get; set; }

        public int TotalPecas => pecas_boas + pecas_defeituosas;

        public double TaxaPerda
        {
            get
            {
                if (TotalPecas == 0) return 0;
                return (double)pecas_defeituosas / TotalPecas * 100;

            }
        }

        public Color CorTaxa
        {
            get
            {
                if (TaxaPerda < 10) return Color.Green;
                if (TaxaPerda < 30) return Color.Orange;
                return Color.Red;
            }
        }

        
    }
}