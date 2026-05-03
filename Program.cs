using System.Drawing;
using SnakeGame;

Block[,] board = new Block[Configuration.Row, Configuration.Column];
board[8, 7] = new Block { Snake = new Snake() { CurrentPosition = new Position(8, 7) } ,Color = Color.Green};
var result = true;
var chamar = true;
Console.Clear();
while (result)
{
    if (chamar)
    {
        InsertApple(board);
    }
    GetBoard();
    ConsoleKey key = ConsoleKey.UpArrow;
    await Task.Delay(240);
    if (Console.KeyAvailable)
    {
        key = Console.ReadKey(true).Key;
    }
    else
    {
        key = GetLastKey();
    };
    
    result = await UpdateSnake(key);
    Console.Clear();
}

void GetBoard()
{
    for (var row = 0; row < Configuration.Row; row++)
    {
        for (var column = 0; column < Configuration.Column; column++)
        {
            var block = board[row, column] ?? new Block() { Color = Color.Gray };
            if (block.Color == Color.Gray)
            {
                Console.BackgroundColor = ConsoleColor.Black;
                Console.Write(" # ");
            }
            else if (block.Color == Color.Red)
            {
                var previous = Console.ForegroundColor;
                Console.ForegroundColor = ConsoleColor.DarkRed;
                
                Console.BackgroundColor = ConsoleColor.Red;
                Console.Write(" █ ");

                Console.ForegroundColor = previous;
            }
            else
            {
                var previous = Console.ForegroundColor;
                Console.BackgroundColor = ConsoleColor.Green;
                if (block.Snake.NextSnake == null)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                }
                Console.Write(" █ ");

                Console.ForegroundColor = previous;
            }
            
           
            Console.ResetColor();
        }
        Console.ResetColor();
        Console.WriteLine(" ");
    } 
}

ConsoleKey GetKey()
    => Console.ReadKey().Key;

ConsoleKey GetLastKey()
{
    var snakePosition = GetSnake(board);
    var snake = board[snakePosition.Row, snakePosition.Column];
    ConsoleKey key = ConsoleKey.UpArrow;
    switch (snake.Side)
    {
        case "UpArrow":
            key = ConsoleKey.UpArrow;
            break;
        case "DownArrow":
            key = ConsoleKey.DownArrow;
            break;
        case "LeftArrow":
            key = ConsoleKey.LeftArrow;
            break;
        case "RightArrow":
            key = ConsoleKey.RightArrow;
            break;
    }

    return key;
}

async Task<bool> UpdateSnake(ConsoleKey key)
{
    var snakePosition = GetSnake(board);
    Console.WriteLine($"{snakePosition.Row}, {snakePosition.Column}");
    var side = "";
    var position = new Position();
    
    if (key == ConsoleKey.UpArrow)
    {
        if (snakePosition.Row - 1 < 0)
            return false;

        position = new Position(snakePosition.Row - 1, snakePosition.Column);
            
        side = "UpArrow";
    }
    else if (key == ConsoleKey.DownArrow)
    {
        if (snakePosition.Row + 1 > Configuration.Row)
            return false;

        position = new Position(snakePosition.Row + 1, snakePosition.Column);
        
        side = "DownArrow";
    }
  
    else if (key == ConsoleKey.LeftArrow)
    {
        if (snakePosition.Column - 1 < 0)
            return false;

        position = new Position(snakePosition.Row , snakePosition.Column - 1);
            
        side = "LeftArrow";
    }
    else if (key == ConsoleKey.RightArrow)
    {
        if (snakePosition.Column + 1 > Configuration.Column)
            return false;

        position = new Position(snakePosition.Row , snakePosition.Column + 1);
        
        side = "RightArrow";
    }
    
    var snake = board[snakePosition.Row, snakePosition.Column].Snake;
    snake.AddNewPosition(position);

    if (board[position.Row, position.Column] is not null && board[position.Row, position.Column].Color == Color.Red)
    {
        AddInLastSnake(snake,new Snake());
        chamar = true;
    }
    else
    {
        chamar = false;
        board[snakePosition.Row, snakePosition.Column] = null;
    }
    
    board[position.Row, position.Column] = new Block { Snake = snake ,Color = Color.Green, Side = side};
    UpdatePositionInPrevious(snake);
    ClearBoard(snake);
    
    return true;
}

Position GetSnake(Block[,] board)
{
    Position positionSnake = null;
    for (var row = 0; row < Configuration.Row; row++)
    {
        for (var column = 0; column < Configuration.Column; column++)
        {
            if (board[row, column] != null &&  board[row,column].Snake != null && board[row, column].Snake.NextSnake == null)
                positionSnake = board[row, column].Snake.CurrentPosition;
        }
    }

    return positionSnake;
}

void InsertApple(Block[,] board)
{
    var isSuccess = false;
    var tentativas =0 ;
    while (tentativas <= Configuration.Column * Configuration.Row && !isSuccess)
    {
        var random = new Random();
         var columnRandom = random.Next(0, Configuration.Column -1);
         var rowRandom = random.Next(0, Configuration.Row -1 );
        
        var block = board[rowRandom,columnRandom];
        if (block is null || block.Snake is null)
        {
            board[rowRandom,columnRandom] = new Block() { Color = Color.Red };
            isSuccess = true;
        }

        tentativas++;
    }
}

void AddInLastSnake(Snake snake,Snake newSnake)
{
    if(snake.PreviousSnake is null)
    {
        snake.PreviousSnake = newSnake;
        
        newSnake.CurrentPosition = snake.Previous!;
        newSnake.NextSnake = snake;
        return;
    }
    AddInLastSnake(snake.PreviousSnake, newSnake);
}

void UpdatePositionInPrevious(Snake current)
{
    if (current.PreviousSnake is null || current.Previous is null)
        return;

    if (board[current.Previous.Row, current.Previous.Column] is null)
        board[current.Previous.Row, current.Previous.Column] = new Block();

    current.PreviousSnake.AddNewPosition(current.Previous);
    board[current.Previous.Row, current.Previous.Column].Snake  = current.PreviousSnake;
    board[current.Previous.Row, current.Previous.Column].Color = Color.Green;

    UpdatePositionInPrevious(current.PreviousSnake);
}

void ClearBoard(Snake current)
{
    if (current.PreviousSnake is null)
    {
        board[current.Previous.Row, current.Previous.Column] = null;
        return;
    }   
    ClearBoard(current.PreviousSnake);
}