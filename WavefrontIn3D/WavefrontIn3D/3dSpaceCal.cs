using ObjLoader.Loader.Data;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WavefrontIn3D
{
    internal class _3dSpaceCal
    {
        public (double,double) RelativeRotationZ(double CamR, double CamX, double CamY, double X, double Y)
        {
            double[] CVA_EquationOnCam = { Math.Sin(CamR), -Math.Cos(CamR), Math.Sin(CamR) * CamX - Math.Cos(CamR) * CamY };
            double[] CVA_NormalEquationOnPoint = { Math.Cos(CamR), Math.Sin(CamR), Math.Cos(CamR) * X + Math.Sin(CamR) * Y };
            double SharedPointY = (CVA_NormalEquationOnPoint[2] - (CVA_NormalEquationOnPoint[0] * (CVA_EquationOnCam[2] - CVA_EquationOnCam[1] / CVA_EquationOnCam[0]))) / CVA_NormalEquationOnPoint[1];
            double SharedPointX = (CVA_NormalEquationOnPoint[2] - CVA_NormalEquationOnPoint[1] * SharedPointY) / CVA_NormalEquationOnPoint[0];
            


            return (SharedPointY, SharedPointX);
        }
    }
}
