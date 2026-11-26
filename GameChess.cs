using System;
using System.Drawing;

namespace chessProj
{
    internal class GameChess
    {
        private Piece[,] pieces = new Piece[8, 8];
        private Piece.PieceColor turn = Piece.PieceColor.White;

        public GameChess()
        {
            SetUpPieces();
        }

        private void SetUpPieces()
        {
            Piece.PieceColor white = Piece.PieceColor.White;
            Piece.PieceColor black = Piece.PieceColor.Black;

            // הכלים הלבנים בשורה 7
            pieces[0, 7] = new Rook(white, new Point(0, 7));
            pieces[1, 7] = new Knight(white, new Point(1, 7));
            pieces[2, 7] = new Bishop(white, new Point(2, 7));
            pieces[3, 7] = new Queen(white, new Point(3, 7));
            pieces[4, 7] = new King(white, new Point(4, 7));
            pieces[5, 7] = new Bishop(white, new Point(5, 7));
            pieces[6, 7] = new Knight(white, new Point(6, 7));
            pieces[7, 7] = new Rook(white, new Point(7, 7));

            // הכלים השחורים בשורה 0
            pieces[0, 0] = new Rook(black, new Point(0, 0));
            pieces[1, 0] = new Knight(black, new Point(1, 0));
            pieces[2, 0] = new Bishop(black, new Point(2, 0));
            pieces[3, 0] = new Queen(black, new Point(3, 0));
            pieces[4, 0] = new King(black, new Point(4, 0));
            pieces[5, 0] = new Bishop(black, new Point(5, 0));
            pieces[6, 0] = new Knight(black, new Point(6, 0));
            pieces[7, 0] = new Rook(black, new Point(7, 0));

            // בכל עמודה יש רגלי לבן ורגלי שחור
            for (int x = 0; x < 8; x++)
            {
                pieces[x, 6] = new Pawn(white, new Point(x, 6));
                pieces[x, 1] = new Pawn(black, new Point(x, 1));
            }
        }

        // הלוח משתמש בפעולה הזאת כדי לדעת איזה כלי לצייר
        public Piece GetPieceAt(Point square)
        {
            if (square.X < 0 || square.X > 7)
                return null;

            if (square.Y < 0 || square.Y > 7)
                return null;

            return pieces[square.X, square.Y];
        }

        // האם השחקן יכול לבחור את הכלי הזה בתור הנוכחי?
        public bool CanSelect(Point square)
        {
            Piece piece = GetPieceAt(square);

            if (piece == null)
                return false;

            return piece.GetPieceColor() == turn;
        }

        public bool TryMove(Point from, Point to)
        {
            if (!CanSelect(from))
                return false;

            if (to.X < 0 || to.X > 7 || to.Y < 0 || to.Y > 7)
                return false;

            Piece moving = pieces[from.X, from.Y];
            Piece target = pieces[to.X, to.Y];

            // אם יש כלי ביעד, בודקים אם מותר לאכול אותו
            if (target != null)
            {
                if (target.GetPieceColor() == turn)
                    return false;

                if (target.GetPieceType() == Piece.Piecetype.king)
                    return false;
            }

            if (!CanPieceMove(moving, from, to))
                return false;

            // מנסים את המהלך במערך
            pieces[to.X, to.Y] = moving;
            pieces[from.X, from.Y] = null;

            // אם המלך שלנו בשח, מחזירים את שני התאים למצב הקודם
            if (KingInCheck(turn))
            {
                pieces[from.X, from.Y] = moving;
                pieces[to.X, to.Y] = target;
                return false;
            }

            moving.SetPieceLocation(to);

            // רגלי שהגיע לקצה הופך למלכה
            if (moving.GetPieceType() == Piece.Piecetype.pawn)
            {
                if (to.Y == 0 || to.Y == 7)
                    pieces[to.X, to.Y] = new Queen(turn, to);
            }

            if (turn == Piece.PieceColor.White)
                turn = Piece.PieceColor.Black;
            else
                turn = Piece.PieceColor.White;

            return true;
        }

        // האם סוג הכלי מאפשר את התנועה הזאת?
        private bool CanPieceMove(Piece piece, Point from, Point to)
        {
            if (from == to)
                return false;

            // המרחק בעמודות והמרחק בשורות
            int dx = Math.Abs(to.X - from.X);
            int dy = Math.Abs(to.Y - from.Y);

            Piece.Piecetype type = piece.GetPieceType();

            if (type == Piece.Piecetype.pawn)
                return CanPawnMove(piece, from, to);

            if (type == Piece.Piecetype.knight)
                return (dx == 2 && dy == 1) || (dx == 1 && dy == 2);

            if (type == Piece.Piecetype.king)
                return dx <= 1 && dy <= 1;

            bool straight;

            if (dx == 0 || dy == 0)
                straight = true;
            else
            {
                straight = false;
            }
            bool diagonal = (dx == dy);

            if (type == Piece.Piecetype.rook && straight)
                return PathClear(from, to);

            if (type == Piece.Piecetype.bishop && diagonal)
                return PathClear(from, to);

            if (type == Piece.Piecetype.queen && (straight || diagonal))
                return PathClear(from, to);

            return false;
        }

        private bool CanPawnMove(Piece pawn, Point from, Point to)
        {
            // לבן מתקדם לכיוון שורה 0, שחור לכיוון שורה 7
            int direction = -1;
            int startRow = 6;

            if (pawn.GetPieceColor() == Piece.PieceColor.Black)
            {
                direction = 1;
                startRow = 1;
            }

            // תנועה קדימה באותה עמודה
            if (from.X == to.X)
            {
                if (pieces[to.X, to.Y] != null)
                    return false;

                if (to.Y == from.Y + direction)
                    return true;

                // בצעד כפול גם המשבצת שבאמצע צריכה להיות ריקה
                if (from.Y == startRow && to.Y == from.Y + 2 * direction)
                    return pieces[from.X, from.Y + direction] == null;

                return false;
            }

            // אכילה באלכסון
            if (Math.Abs(to.X - from.X) == 1 && to.Y == from.Y + direction)
                return pieces[to.X, to.Y] != null;

            return false;
        }

        // בודקים את המשבצות שבין נקודת ההתחלה לנקודת הסיום
        private bool PathClear(Point from, Point to)
        {
            int x = from.X;
            int y = from.Y;

            while (x != to.X || y != to.Y)
            {
                if (x < to.X)
                    x++;
                else if (x > to.X)
                    x--;

                if (y < to.Y)
                    y++;
                else if (y > to.Y)
                    y--;

                // הגענו ליעד ועברנו את כל המשבצות שבדרך
                if (x == to.X && y == to.Y)
                    return true;

                if (pieces[x, y] != null)
                    return false;
            }

            return true;
        }

        private bool KingInCheck(Piece.PieceColor color)
        {
            // קודם מוצאים את המלך שלנו
            for (int x = 0; x < 8; x++)
            {
                for (int y = 0; y < 8; y++)
                {
                    Piece piece = pieces[x, y];

                    if (piece != null && piece.GetPieceColor() == color)
                    {
                        if (piece.GetPieceType() == Piece.Piecetype.king)
                            return EnemyCanReach(new Point(x, y), color);
                    }
                }
            }

            return false;
        }

        private bool EnemyCanReach(Point king, Piece.PieceColor kingColor)
        {
            // עוברים על כלי היריב ובודקים אם אחד מהם יכול להגיע למלך
            for (int x = 0; x < 8; x++)
            {
                for (int y = 0; y < 8; y++)
                {
                    Piece piece = pieces[x, y];

                    if (piece != null && piece.GetPieceColor() != kingColor)
                    {
                        if (CanPieceMove(piece, new Point(x, y), king))
                            return true;
                    }
                }
            }

            return false;
        }
    }
}