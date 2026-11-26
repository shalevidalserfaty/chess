using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace chessProj
{
    internal class Bishop : Piece
    {
        public Bishop(PieceColor color, Point location) : base(Piecetype.bishop, color, location)
        {

        }

    }
}
