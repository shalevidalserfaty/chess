using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace chessProj
{
    internal class Piece
    {
        private Piecetype type;
        private PieceColor color;
        private Point location;

        public void SetPieceLocation(Point newLocation)
        {
            this.location = newLocation;
        }
        public Piecetype GetPieceType()
        {
            return type;
        }

        public PieceColor GetPieceColor()
        {
            return color;
        }

        public Point GetPieceLocation()
        {
            return location;
        }
        public enum Piecetype
        {
            king, queen, rook, bishop, knight, pawn
        }
        public enum PieceColor
        {
            White,
            Black
        }

        public Piece(Piecetype type, PieceColor color, Point location)
        {
            this.type = type;
            this.color = color;
            this.location = location;
        }

        public Image GetPieceImage()
        {
            // White pieces
            if (color == PieceColor.White)
            {
                if (type == Piecetype.king)
                    return Properties.Resources.whiteKing_png;

                if (type == Piecetype.queen)
                    return Properties.Resources.whiteQueen_png;

                if (type == Piecetype.rook)
                    return Properties.Resources.whiteRook_png;

                if (type == Piecetype.bishop)
                    return Properties.Resources.whiteBishop_png;

                if (type == Piecetype.knight)
                    return Properties.Resources.whiteKnight_png;

                if (type == Piecetype.pawn)
                    return Properties.Resources.whitePawn_png;
            }

            // Black pieces
            else
            {
                if (type == Piecetype.king)
                    return Properties.Resources.blackKing_png;

                if (type == Piecetype.queen)
                    return Properties.Resources.blackQueen_png;

                if (type == Piecetype.rook)
                    return Properties.Resources.blackRook_png;

                if (type == Piecetype.bishop)
                    return Properties.Resources.blackBishop_png;

                if (type == Piecetype.knight)
                    return Properties.Resources.blackKnight_png;

                if (type == Piecetype.pawn)
                    return Properties.Resources.blackPawn_png;
            }

            return null;
        }


    }
}

