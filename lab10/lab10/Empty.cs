using System;
using System.Collections.Generic;
using System.Text;
using System.Drawing;

namespace lab10
{
    public class Empty : Cell
    {
        public Empty(int x, int y) : base(x, y) { }

        public override Image Open()
        {
            return Properties.Resources.Empty;
        }
    }
}
