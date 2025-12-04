using System;
using System.Collections.Generic;
using System.Text;
using System.Drawing;

namespace lab10
{
    public class Cell
    {
        public int X { get; protected set; }
        public int Y { get; protected set; }

        public Cell(int x, int y)
        {
            X = x;
            Y = y;
        }

        public virtual Image Open()
        {
            return null;
        }
    }
}
