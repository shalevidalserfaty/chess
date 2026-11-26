using System;
using System.Drawing;
using System.Windows.Forms;

namespace chessProj
{
    public class Board
    {
        private readonly TableLayoutPanel chessBoard;
        private readonly GameChess game;

        // null means that no square is currently selected.
        private Point? selectedSquare;

        public Board(int formHeight, int formWidth)
        {
            game = new GameChess();

            chessBoard = new TableLayoutPanel();
            chessBoard.RowCount = 8;
            chessBoard.ColumnCount = 8;

            CreateSquares();
            reSize(formHeight, formWidth);
            DrawPieces();
        }

        public TableLayoutPanel GetChessBoard()
        {
            return chessBoard;
        }

        private void CreateSquares()
        {
            for (int i = 0; i < 8; i++)
            {
                chessBoard.ColumnStyles.Add(
                    new ColumnStyle(SizeType.Absolute, 1));

                chessBoard.RowStyles.Add(
                    new RowStyle(SizeType.Absolute, 1));
            }

            for (int y = 0; y < 8; y++)
            {
                for (int x = 0; x < 8; x++)
                {
                    Panel square = new Panel();
                    square.Dock = DockStyle.Fill;
                    square.Margin = Padding.Empty;
                    square.BackColor = SquareColor(x, y);
                    square.BackgroundImageLayout = ImageLayout.Zoom;
                    square.Click += SquareClick;

                    chessBoard.Controls.Add(square, x, y);
                }
            }
        }

        private Color SquareColor(int x, int y)
        {
            if ((x + y) % 2 == 0)
                return Color.White;

            return Color.DarkCyan;
        }

        public void reSize(int formHeight, int formWidth)
        {
            int squareSize = Math.Min(formHeight, formWidth) / 8;

            chessBoard.SuspendLayout();

            chessBoard.Size = new Size(squareSize * 8, squareSize * 8);

            for (int i = 0; i < 8; i++)
            {
                chessBoard.ColumnStyles[i].Width = squareSize;
                chessBoard.RowStyles[i].Height = squareSize;
            }

            chessBoard.ResumeLayout();
        }

        private void DrawPieces()
        {
            for (int y = 0; y < 8; y++)
            {
                for (int x = 0; x < 8; x++)
                {
                    Control square = chessBoard.GetControlFromPosition(x, y);
                    Piece piece = game.GetPieceAt(new Point(x, y));

                    if (piece == null)
                        square.BackgroundImage = null;
                    else
                        square.BackgroundImage = piece.GetPieceImage();
                }
            }
        }

        private void SquareClick(object sender, EventArgs e)
        {
            Panel square = (Panel)sender;
            var position = chessBoard.GetPositionFromControl(square);
            Point clicked = new Point(position.Column, position.Row);

            // Clicking the selected piece again cancels the selection.
            if (selectedSquare == clicked)
            {
                SelectSquare(null);
                return;
            }

            // Clicking one of the current player's pieces selects it.
            if (game.CanSelect(clicked))
            {
                SelectSquare(clicked);
                return;
            }

            // With a selected piece, this click is a move attempt.
            if (selectedSquare.HasValue &&
                game.TryMove(selectedSquare.Value, clicked))
            {
                SelectSquare(null);
                DrawPieces();
            }
        }

        private void SelectSquare(Point? next)
        {
            if (selectedSquare.HasValue)
            {
                Point previous = selectedSquare.Value;
                Control square = chessBoard.GetControlFromPosition(
                    previous.X, previous.Y);

                square.BackColor = SquareColor(previous.X, previous.Y);
            }

            selectedSquare = next;

            if (selectedSquare.HasValue)
            {
                Point current = selectedSquare.Value;
                Control square = chessBoard.GetControlFromPosition(
                    current.X, current.Y);

                square.BackColor = Color.Gold;
            }
        }
    }
}
