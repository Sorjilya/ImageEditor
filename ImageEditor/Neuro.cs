using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FindOutNumber
{
    class Neuro
    {
        public int InputsCount = 0;
        public List<Layer> layers = new List<Layer>();

        public void CopyTo(ref Neuro aDestination)
        {
            aDestination.InputsCount = this.InputsCount;
            aDestination.layers.Clear();
            for (int i = 0; i < this.layers.Count; i++)
            {
                aDestination.addlayer(this.layers[i].NeuronsCount);

                for (int j = 0; j < this.layers[i].P.Count; j++)
                {
                    aDestination.layers[i].P[j] = this.layers[i].P[j];

                    for (int k = 0; k < this.layers[i].weights[j].Length; k++)
                    {
                        aDestination.layers[i].weights[j][k] = this.layers[i].weights[j][k];
                    }
                }
            }
        }

        public Neuro(int aInputsCount)
        {
            InputsCount = aInputsCount;
        }
        public void addlayer(int n)
        {
            int kolvopredsloia = 0;
            if (layers.Count == 0)
            {
                kolvopredsloia = InputsCount;
            }
            else
            {
                kolvopredsloia = layers[layers.Count - 1].NeuronsCount;
            }
            Layer sloi = new Layer(n, kolvopredsloia);
            layers.Add(sloi);
        }
        Random rnd = new Random();

        public void randomize(float MaxValue)
        {
            for (int i = 0; i < layers.Count; i++)
            {
                for (int j = 0; j < layers[i].NeuronsCount; j++)
                {
                    layers[i].P[j] = (rnd.NextDouble() * 2 - 1) * MaxValue;
                    for (int k = 0; k < layers[i].weights[j].Length; k++)
                    {
                        layers[i].weights[j][k] = (rnd.NextDouble() * 2 - 1) * MaxValue;
                    }
                }
            }
        }

        public void randomize(float MaxValue, float MaxPotencial)
        {
            for (int i = 0; i < layers.Count; i++)
            {
                for (int j = 0; j < layers[i].NeuronsCount; j++)
                {
                    layers[i].P[j] = (rnd.NextDouble() * 2 - 1) * MaxPotencial;
                    for (int k = 0; k < layers[i].weights[j].Length; k++)
                    {
                        layers[i].weights[j][k] = (rnd.NextDouble() * 2 - 1) * MaxValue;
                    }
                }
            }
        }
        double Activation(double avalue)
        {
            return avalue / (Math.Abs(avalue) + 1);
        }
        public double[] Predict(double[] aInput)
        {
            List<double> znach = new List<double>();
            for (int i = 0; i < aInput.Length; i++)
            {
                znach.Add(aInput[i]);
            }

            for (int i = 0; i < layers.Count; i++)
            {


                for (int j = 0; j < layers[i].NeuronsCount; j++)
                {
                    double neironvalue = layers[i].P[j];
                    for (int k = 0; k < znach.Count; k++)
                    {
                        neironvalue += layers[i].weights[j][k] * znach[k];


                    }
                    layers[i].neurovalues[j] = Activation(neironvalue);
                }
                znach = layers[i].neurovalues;

            }
            return znach.ToArray();

        }

        public virtual void Evolutionate(float aMutationPower)
        {
            for (int i = 0; i < layers.Count; i++)
            {
                for (int j = 0; j < layers[i].NeuronsCount; j++)
                {
                    layers[i].P[j] += (rnd.NextDouble() * 2 - 1) * aMutationPower;
                    for (int k = 0; k < layers[i].weights[j].Length; k++)
                    {
                        layers[i].weights[j][k] += (rnd.NextDouble() * 2 - 1) * aMutationPower;
                    }
                }
            }
        }
    }
}
