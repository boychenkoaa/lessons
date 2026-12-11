/*
тут пока помойка, потом разберу
*/
namespace TilesGame
{
    public struct Element
    {
        public const char EMPTY = '0';
        public char Symbol;
        public Element(char c) { Symbol = c; }
    }

    public struct Board
    {
        public int size;
        public Element[,] cells;
        public Board(int s)
        {
            size = s;
            cells = new Element[size, size];
            for (int x = 0; x < size; x++)
                for (int y = 0; y < size; y++) cells[x, y] = new Element(Element.EMPTY);
        }
    }

    public struct BoardState
    {
        public readonly Board Board;
        public readonly int Score;

        public BoardState(Board board, int score)
        {
            Board = board;
            Score = score;
        }
    }

    public static partial class Game
    {
        static Random r = new Random();
        static char[] symbols = { 'A', 'B', 'C', 'D', 'E', 'F' };

        public static void Draw(Board board)
        {
            Console.WriteLine("  0 1 2 3 4 5 6 7");
            for (int i = 0; i < 8; i++)
            {
                Console.Write(i + " ");
                for (int j = 0; j < 8; j++)
                {
                    Console.Write(board.cells[i, j].Symbol + " ");
                }
                Console.WriteLine();
            }
            Console.WriteLine();
        }

        public static Board CloneBoard(Board board) {
            Board b = new Board(board.size);
            for (int row = 0; row < board.size; row++)
                for (int col = 0; col < board.size; col++)
                    b.cells[row, col] = board.cells[row, col];
            return b;
        }
    }
    // See https://aka.ms/new-console-template for more information
    Console.WriteLine("Hello, World!");
