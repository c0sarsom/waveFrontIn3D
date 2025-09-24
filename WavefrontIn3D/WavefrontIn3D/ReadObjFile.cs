using ObjParser;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WavefrontIn3D
{
    internal class ReadObjFile
    {
        List<string> verticeData = new List<string>();
        List<string> textureData = new List<string>();
        List<string> faceData = new List<string>();
        public void ReadOBJ(string filename)
        {
            // Initialize
            var obj = new Obj();
           
            // Read Wavefront OBJ file
            obj.LoadObj(filename);
            (verticeData, textureData, faceData) = obj.WriteObjArray();
            Console.WriteLine(verticeData[0]);
            // Write OBJ file
            //obj.WriteObjFile([output path]);
        }
        public double[,] GetVertices() 
        {
            double[,] vertices = new double[verticeData.Count, 3];
            for (int u = 0; u >= verticeData.Count; u++)
            {
                verticeData[u].Split(' ');
                vertices[u, 0] = Convert.ToDouble(verticeData[u][1]);
                vertices[u, 1] = Convert.ToDouble(verticeData[u][2]);
                vertices[u, 2] = Convert.ToDouble(verticeData[u][3]);
            }
            return vertices;
        }
        public List<string> GetTextureVertices() { return textureData; }
        public List<string> GetFaces() { return faceData; }
    }

}