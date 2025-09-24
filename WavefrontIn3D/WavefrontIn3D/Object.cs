using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.AxHost;

namespace WavefrontIn3D
{
    internal class Object
    {
        private double[] position = new double[3];
        private double[] rotation = new double[3];
        private double[] scale = new double[3];
        public double[] Position { get => position; set => position = value; }
        public double[] Rotation { get => rotation; set => rotation = value; }
        public double[] Scale { get => scale; set => scale = value; }
        public Object(double[] position, double[] rotation, double[] scale)
        {
            Position = position;
            Rotation = rotation;
            Scale = scale;
        }
        public double[,] GetGlobalVerticePos(double[,] RawVertices)
        {
            double[,] globalVerticePos = new double[RawVertices.GetLength(0),3];
            for (int i = 0; i < RawVertices.GetLength(0); i++)
            { 
                RawVertices[i, 1] = RawVertices[i, 1] * Math.Cos(rotation[0]*(Math.PI / 180)) - RawVertices[i, 2] * Math.Sin(rotation[0] * (Math.PI / 180));
                RawVertices[i, 2] = RawVertices[i, 1] * Math.Sin(rotation[0] * (Math.PI / 180)) + RawVertices[i, 2] * Math.Cos(rotation[0] * (Math.PI / 180));
                RawVertices[i, 0] = RawVertices[i, 0] * Math.Cos(rotation[1] * (Math.PI / 180)) + RawVertices[i, 2] * Math.Sin(rotation[1] * (Math.PI / 180));
                RawVertices[i, 2] = -RawVertices[i, 0] * Math.Sin(rotation[1] * (Math.PI / 180)) + RawVertices[i, 2] * Math.Cos(rotation[1] * (Math.PI / 180));
                RawVertices[i, 0] = RawVertices[i, 0] * Math.Cos(rotation[2] * (Math.PI / 180)) - RawVertices[i, 1] * Math.Sin(rotation[2] * (Math.PI / 180));
                RawVertices[i, 1] = RawVertices[i, 0] * Math.Sin(rotation[2] * (Math.PI / 180)) + RawVertices[i, 1] * Math.Cos(rotation[2] * (Math.PI / 180));
                for (int j = 0; j < 3; j++)
                {
                    globalVerticePos[i,j] = position[j] + RawVertices[i,j] * scale[j];
                }
            }
            return globalVerticePos;
        }
    }
}
