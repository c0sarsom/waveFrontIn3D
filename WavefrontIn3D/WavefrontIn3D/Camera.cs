using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WavefrontIn3D
{
    internal class Camera
    {
        private double[] position = new double[3];
        private double[] rotation = new double[3];
        private double[] fov = new double[2];
        public double[] Position { get => position; set => position = value; }
        public double[] Rotation { get => rotation; set => rotation = value; }
        public double[] FOV { get => fov; set => fov = value; }
        public Camera(double[] position, double[] rotation, double[] fov)
        {
            Position = position;
            Rotation = rotation;
            FOV = fov;
        }
    }
}
