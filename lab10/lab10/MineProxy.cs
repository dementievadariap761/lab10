using System;
using System.Collections.Generic;
using System.Text;
using System.Drawing;

namespace lab10
{
    public class MineProxy : CellProxy
    {
        public MineProxy(int x, int y) : base(x, y) { }

        public override Image Open()
        {
            if (realCell == null)
                realCell = new Mine(X, Y);

            return realCell.Open();
        }
    }
}
