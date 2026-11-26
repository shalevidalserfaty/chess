using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace chessProj
{
    internal class Knight : Piece
    {
        public Knight(PieceColor color, Point location) : base(Piecetype.knight, color, location)
        {

        }

    }
}