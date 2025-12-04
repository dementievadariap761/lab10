using System;
using System.Collections.Generic;
using System.Text;
using System.Drawing;

namespace lab10
{
    public class CellProxy : Cell
    {
        protected Cell realCell = null;

        public CellProxy(int x, int y) : base(x, y) { }

        public override Image Open()
        {
            if (realCell == null)
                realCell = new Empty(X, Y);

            return realCell.Open();
        }
    }

}
