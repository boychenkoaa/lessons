using BS = TilesGame.BoardState;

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

    public enum MatchDirection { Horizontal, Vertical }

    public struct Match
    {
        public readonly MatchDirection Direction;
        public readonly int Row;
        public readonly int Col;
        public readonly int Length;

        public Match(MatchDirection direction, int row, int col, int length)
        {
            Direction = direction;
            Row = row;
            Col = col;
            Length = length;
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
        private static readonly Random r = new Random();
        private static readonly char[] symbols = { 'A', 'B', 'C', 'D', 'E', 'F' };

        public static TOut Pipe<TIn, TOut>(this TIn input, Func<TIn, TOut> func)
        {
            return func(input);
        }

        public static BoardState InitializeGame(int boardSize = 8)
        {
            return new BoardState(new Board(boardSize), 0)
                .Pipe(FillEmptySpaces)
                .Pipe(ProcessCascade);
        }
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

        public static Board CloneBoard(Board board)
        {
            Board b = new Board(board.size);
            for (int row = 0; row < board.size; row++)
                for (int col = 0; col < board.size; col++)
                    b.cells[row, col] = board.cells[row, col];
            return b;
        }

        // Поиск комбинаций
        public static List<Match> FindMatches(Board board)
        {
            var matches = new List<Match>();

            // Горизонтальные комбинации
            for (int row = 0; row < board.size; row++)
            {
                int startCol = 0;
                for (int col = 1; col < board.size; col++)
                {
                    // Пропускаем пустые ячейки в начале строки
                    if (board.cells[row, startCol].Symbol == Element.EMPTY)
                    {
                        startCol = col;
                        continue;
                    }

                    // Если текущая ячейка пустая, обрываем текущую последовательность
                    if (board.cells[row, col].Symbol == Element.EMPTY)
                    {
                        AddMatchIfValid(matches, row, startCol, col - startCol, MatchDirection.Horizontal);
                        startCol = col + 1;
                        continue;
                    }

                    // Проверяем совпадение символов для непустых ячеек
                    if (board.cells[row, col].Symbol != board.cells[row, startCol].Symbol)
                    {
                        AddMatchIfValid(matches, row, startCol, col - startCol, MatchDirection.Horizontal);
                        startCol = col;
                    }
                    else if (col == board.size - 1)
                    {
                        AddMatchIfValid(matches, row, startCol, col - startCol + 1, MatchDirection.Horizontal);
                    }
                }
            }

            // Вертикальные комбинации
            for (int col = 0; col < board.size; col++)
            {
                int startRow = 0;
                for (int row = 1; row < board.size; row++)
                {
                    // Пропускаем пустые ячейки в начале столбца
                    if (board.cells[startRow, col].Symbol == Element.EMPTY)
                    {
                        startRow = row;
                        continue;
                    }

                    // Если текущая ячейка пустая, обрываем текущую последовательность
                    if (board.cells[row, col].Symbol == Element.EMPTY)
                    {
                        AddMatchIfValid(matches, startRow, col, row - startRow, MatchDirection.Vertical);
                        startRow = row + 1;
                        continue;
                    }

                    // Проверяем совпадение символов для непустых ячеек
                    if (board.cells[row, col].Symbol != board.cells[startRow, col].Symbol)
                    {
                        AddMatchIfValid(matches, startRow, col, row - startRow, MatchDirection.Vertical);
                        startRow = row;
                    }
                    else if (row == board.size - 1)
                    {
                        AddMatchIfValid(matches, startRow, col, row - startRow + 1, MatchDirection.Vertical);
                    }
                }
            }

            return matches;
        }

        private static void AddMatchIfValid(List<Match> matches, int row, int col,
            int length, MatchDirection direction)
        {
            // Учитываем только комбинации из 3 и более элементов (ТЗ)
            if (length >= 3)
            {
                matches.Add(new Match(direction, row, col, length));
            }
        }

        // Удаление комбинаций
        public static BoardState RemoveMatches(BoardState state, List<Match> matches)
        {
            if (matches == null || matches.Count == 0)
                return state;

            // Шаг 1: Помечаем ячейки для удаления
            Element[,] markedCells = MarkCellsForRemoval(state.Board, matches);

            // Шаг 2: Применяем гравитацию
            Element[,] gravityAppliedCells = ApplyGravity(markedCells, state.Board.size);

            // Шаг 3: Подсчитываем очки
            int removedCount = matches.Sum(m => m.Length);
            int newScore = state.Score + CalculateScore(removedCount);

            // Возвращаем НОВОЕ состояние
            return new BoardState(
                new Board { size = state.Board.size, cells = gravityAppliedCells },
                newScore
            );
        }

        private static Element[,] MarkCellsForRemoval(Board board, List<Match> matches)
        {
            Element[,] newCells = (Element[,])board.cells.Clone();

            foreach (var match in matches)
            {
                for (int i = 0; i < match.Length; i++)
                {
                    int row = match.Direction == MatchDirection.Horizontal ? match.Row : match.Row + i;
                    int col = match.Direction == MatchDirection.Horizontal ? match.Col + i : match.Col;

                    newCells[row, col] = new Element { Symbol = Element.EMPTY };
                }
            }

            return newCells;
        }

        private static Element[,] ApplyGravity(Element[,] cells, int size)
        {
            Element[,] newCells = new Element[size, size];

            for (int row = 0; row < size; row++)
            {
                for (int col = 0; col < size; col++)
                {
                    newCells[row, col] = new Element { Symbol = Element.EMPTY };
                }
            }

            for (int col = 0; col < size; col++)
            {
                int newRow = size - 1;
                for (int row = size - 1; row >= 0; row--)
                {
                    if (cells[row, col].Symbol != Element.EMPTY)
                    {
                        newCells[newRow, col] = cells[row, col];
                        newRow--;
                    }
                }
            }

            return newCells;
        }

        private static int CalculateScore(int removedCount)
        {
            // Базовая система подсчета очков: 10 за каждый элемент
            return removedCount * 10;
        }

        // Релаксация поля
        public static BoardState FillEmptySpaces(BoardState state)
        {
            var board = state.Board;
            if (board.cells == null)
                return state;

            Element[,] newCells = (Element[,])board.cells.Clone();

            for (int row = 0; row < board.size; row++)
            {
                for (int col = 0; col < board.size; col++)
                {
                    if (newCells[row, col].Symbol == Element.EMPTY)
                    {
                        newCells[row, col] = new Element
                        {
                            Symbol = symbols[r.Next(symbols.Length)]
                        };
                    }
                }
            }

            return new BoardState(
                new Board { size = board.size, cells = newCells },
                state.Score
            );
        }

        // функция - композиция.
        public static Func<BS, BS> ProcessCascadePipeline()
        {
            return state => state.Board
                .Pipe(FindMatches)
                .Pipe(matches => matches.Count == 0 ? state :
                    state.Pipe(s => RemoveMatches(s, matches))
                        .Pipe(FillEmptySpaces)
                        .Pipe(ProcessCascade));
            }

        // Каскад
        public static BoardState ProcessCascade(BoardState state)
        {
            return state.Pipe(ProcessCascadePipeline()); // ужас)
        }
    }
}
