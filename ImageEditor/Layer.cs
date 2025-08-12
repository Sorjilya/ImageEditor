using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FindOutNumber
{
    class Layer
    {
        public int NeuronsCount;
        public List<double> neurovalues = new List<double>();
        public List<double> P = new List<double>();
        public List<double[]> weights = new List<double[]>();
        public Layer(int anc, int aprevnc)
        {
            NeuronsCount = anc;
            for (int i = 0; i < anc; i++)
            {
                neurovalues.Add(0);
                P.Add(0);
                weights.Add(new double[aprevnc]);
                for (int j = 0; j < aprevnc; j++)
                {
                    weights[i][j] = 0;
                }
            }

        }
    }
}
