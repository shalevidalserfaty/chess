using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace chessProj
{
    internal class King : Piece
    {
        public King(PieceColor color, Point location) : base(Piecetype.king, color, location)
        {

        }

    }
}