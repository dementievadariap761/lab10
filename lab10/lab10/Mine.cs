using System;
using System.Collections.Generic;
using System.Text;
using System.Drawing;

namespace lab10
{
    public class Mine : Cell
    {
        public Mine(int x, int y) : base(x, y) { }

        public override Image Open()
        {
            return Properties.Resources.Mine;
        }
    }
}
