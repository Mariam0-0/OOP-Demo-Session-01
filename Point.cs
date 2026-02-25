using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Demo_Session_01
{
    internal struct Point
    {
        #region Attributes
        public int X {  get; set; }
        public int Y { get; set; }
        #endregion

        #region CTOR

        public Point(int x, int y)
        {
            X = x; Y = y;
        }
        #endregion

        #region Methods

        public double DistanceFromOrigin()
        {
            return Math.Sqrt(X * X + Y * Y);
        }

        public static void GetMessage()
        {
            Console.WriteLine("---Struct---");
        }

        public override string ToString()
        {
            return $"({X}, {Y})";
        }
        #endregion

    }
}
