using System;

namespace ChessPieces
{
    interface ISpecialMove
    {
        bool CanSpecialMove();
        string GetSpecialMoveName();
    }

    abstract class ChessPiece
    {
        protected int _x;
        protected int _y;
        protected string _color;
        protected bool _isAlive;

        public ChessPiece(int x, int y, string color)
        {
            Console.WriteLine($"Конструктор ChessPiece: создание фигуры на позиции ({x},{y}), цвет: {color}");

            if (!IsValidPosition(x, y))
                throw new ArgumentException($"Недопустимая позиция: ({x},{y})");

            _x = x;
            _y = y;
            _color = color;
            _isAlive = true;
        }

        ~ChessPiece()
        {
            Console.WriteLine($"Деструктор ChessPiece: уничтожение фигуры {GetType().Name}");
        }

        public int X => _x;
        public int Y => _y;
        public string Color => _color;

        public bool IsAlive
        {
            get => _isAlive;
            set => _isAlive = value;
        }

        protected bool IsValidPosition(int x, int y)
        {
            return x >= 1 && x <= 8 && y >= 1 && y <= 8;
        }

        public abstract string GetInfo();
    }

    abstract class LightPiece : ChessPiece
    {
        public LightPiece(int x, int y, string color) : base(x, y, color)
        {
            Console.WriteLine($"  Конструктор LightPiece");
        }

        ~LightPiece()
        {
            Console.WriteLine($"  Деструктор LightPiece");
        }
    }

    abstract class HeavyPiece : ChessPiece
    {
        public HeavyPiece(int x, int y, string color) : base(x, y, color)
        {
            Console.WriteLine($"  Конструктор HeavyPiece");
        }

        ~HeavyPiece()
        {
            Console.WriteLine($"  Деструктор HeavyPiece");
        }
    }

    class Pawn : LightPiece
    {
        public Pawn(int x, int y, string color) : base(x, y, color)
        {
            Console.WriteLine($"    Конструктор Pawn");
        }

        ~Pawn()
        {
            Console.WriteLine($"    Деструктор Pawn");
        }

        public override string GetInfo()
        {
            return $"Пешка | Цвет: {_color} | Позиция: ({_x},{_y}) | Статус: {(_isAlive ? "Жива" : "Уничтожена")}";
        }
    }

    class Bishop : LightPiece
    {
        public Bishop(int x, int y, string color) : base(x, y, color)
        {
            Console.WriteLine($"    Конструктор Bishop");
        }

        ~Bishop()
        {
            Console.WriteLine($"    Деструктор Bishop");
        }

        public override string GetInfo()
        {
            return $"Слон | Цвет: {_color} | Позиция: ({_x},{_y}) | Статус: {(_isAlive ? "Жив" : "Уничтожен")}";
        }
    }

    class Rook : HeavyPiece
    {
        public Rook(int x, int y, string color) : base(x, y, color)
        {
            Console.WriteLine($"    Конструктор Rook");
        }

        ~Rook()
        {
            Console.WriteLine($"    Деструктор Rook");
        }

        public void SetPosition(int x, int y)
        {
            _x = x;
            _y = y;
        }

        public override string GetInfo()
        {
            return $"Ладья | Цвет: {_color} | Позиция: ({_x},{_y}) | Статус: {(_isAlive ? "Жива" : "Уничтожена")}";
        }
    }

    class King : HeavyPiece, ISpecialMove
    {
        private bool _hasMoved;

        public King(int x, int y, string color) : base(x, y, color)
        {
            Console.WriteLine($"    Конструктор King");
            _hasMoved = false;
        }

        ~King()
        {
            Console.WriteLine($"    Деструктор King");
        }

        public bool CanSpecialMove()
        {
            return _isAlive && !_hasMoved;
        }

        public string GetSpecialMoveName()
        {
            return "Рокировка";
        }

        public bool Castling(Rook rook)
        {
            if (!CanSpecialMove())
            {
                Console.WriteLine("Рокировка невозможна: король уже двигался или уничтожен!");
                return false;
            }

            if (rook == null || !rook.IsAlive)
            {
                Console.WriteLine("Рокировка невозможна: ладья уничтожена или не существует!");
                return false;
            }

            if (rook.Color != _color)
            {
                Console.WriteLine("Рокировка невозможна: ладья другого цвета!");
                return false;
            }

            if (_y != 1 && _y != 8)
            {
                Console.WriteLine("Рокировка невозможна: король не на первой или восьмой горизонтали!");
                return false;
            }

            if (rook.Y != _y)
            {
                Console.WriteLine("Рокировка невозможна: ладья не на одной линии с королем!");
                return false;
            }

            if (rook.X > _x)
            {
                rook.SetPosition(_x + 1, _y);
                _x += 2;
                _hasMoved = true;
                Console.WriteLine($"Рокировка выполнена! Король на ({_x},{_y}), Ладья на ({rook.X},{rook.Y})");
                return true;
            }
            else if (rook.X < _x)
            {
                rook.SetPosition(_x - 1, _y);
                _x -= 2;
                _hasMoved = true;
                Console.WriteLine($"Рокировка выполнена! Король на ({_x},{_y}), Ладья на ({rook.X},{rook.Y})");
                return true;
            }

            return false;
        }

        public override string GetInfo()
        {
            string castlingStatus = CanSpecialMove() ? "Возможна" : "Невозможна";
            return $"Король | Цвет: {_color} | Позиция: ({_x},{_y}) | Статус: {(_isAlive ? "Жив" : "Уничтожен")} | Рокировка: {castlingStatus}";
        }
    }

    class Program
    {
        static string ReadColor(string message)
        {
            while (true)
            {
                Console.Write(message);
                string input = Console.ReadLine().Trim().ToLower();
                if (input == "w" || input == "white")
                    return "White";
                if (input == "b" || input == "black")
                    return "Black";
                Console.WriteLine("Ошибка! Введите w/b или White/Black.");
            }
        }

        static void Main(string[] args)
        {
            Console.WriteLine("=== Шахматные фигуры ===\n");

            Console.WriteLine("--- Создание фигур ---\n");

            Console.Write("Введите позицию X для пешки (1-8): ");
            int px = int.Parse(Console.ReadLine());
            Console.Write("Введите позицию Y для пешки (1-8): ");
            int py = int.Parse(Console.ReadLine());
            string pc = ReadColor("Введите цвет пешки (w/b): ");
            Pawn pawn = new Pawn(px, py, pc);
            Console.WriteLine();

            Console.Write("Введите позицию X для слона (1-8): ");
            int bx = int.Parse(Console.ReadLine());
            Console.Write("Введите позицию Y для слона (1-8): ");
            int by = int.Parse(Console.ReadLine());
            string bc = ReadColor("Введите цвет слона (w/b): ");
            Bishop bishop = new Bishop(bx, by, bc);
            Console.WriteLine();

            Console.Write("Введите позицию X для ладьи (1-8): ");
            int rx = int.Parse(Console.ReadLine());
            Console.Write("Введите позицию Y для ладьи (1-8): ");
            int ry = int.Parse(Console.ReadLine());
            string rc = ReadColor("Введите цвет ладьи (w/b): ");
            Rook rook = new Rook(rx, ry, rc);
            Console.WriteLine();

            Console.Write("Введите позицию X для короля (1-8): ");
            int kx = int.Parse(Console.ReadLine());
            Console.Write("Введите позицию Y для короля (1-8): ");
            int ky = int.Parse(Console.ReadLine());
            string kc = ReadColor("Введите цвет короля (w/b): ");
            King king = new King(kx, ky, kc);
            Console.WriteLine();

            ChessPiece[] board = new ChessPiece[4];
            board[0] = pawn;
            board[1] = bishop;
            board[2] = rook;
            board[3] = king;

            Console.Clear();
            Console.WriteLine("=== Все фигуры на доске ===\n");
            Console.WriteLine(new string('-', 60));
            for (int i = 0; i < board.Length; i++)
            {
                Console.WriteLine(board[i].GetInfo());
            }
            Console.WriteLine(new string('-', 60));

            Console.WriteLine("\n=== Демонстрация полиморфизма ===\n");
            foreach (var piece in board)
            {
                Console.WriteLine($"Тип: {piece.GetType().Name}");

                if (piece is ISpecialMove specialPiece)
                {
                    Console.WriteLine($"  Специальный ход: {specialPiece.GetSpecialMoveName()}");
                    Console.WriteLine($"  Доступен: {specialPiece.CanSpecialMove()}");
                }

                if (piece is King k)
                {
                    Console.Write("  Выполнить рокировку? (y/n): ");
                    if (Console.ReadLine()?.ToLower() == "y")
                    {
                        k.Castling(rook);
                    }
                }

                Console.WriteLine();
            }

            Console.WriteLine("\n=== Итоговые свойства фигур ===\n");
            Console.WriteLine(new string('-', 60));
            for (int i = 0; i < board.Length; i++)
            {
                Console.WriteLine(board[i].GetInfo());
            }
            Console.WriteLine(new string('-', 60));

            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}