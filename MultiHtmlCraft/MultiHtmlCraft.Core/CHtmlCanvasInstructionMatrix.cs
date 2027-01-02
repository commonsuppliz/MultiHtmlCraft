using System;
using System.Collections.Generic;
using System.Text;

namespace MultiHtmlCraft.Core
{
    public class CHtmlCanvasInstructionMatrix
    {
        public double scaleX { get; }
        public double skewY { get; }
        public double skewX { get; }
        public double scaleY { get; }
        public double translateX { get; }
        public double translateY { get; }

        public CHtmlCanvasInstructionMatrix(double ___scaleX, double ___skewY, double ___skewX, double ___scaleY, double ___translateX, double ___translateY)
        {
            scaleX = ___scaleX; scaleY = ___skewY; this.skewX = ___skewX; scaleY = ___scaleY; translateX = ___translateX; translateY = ___translateY;
        }
    }
}
