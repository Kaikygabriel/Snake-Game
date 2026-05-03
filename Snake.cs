namespace SnakeGame;

public class Snake
{
    public Snake? NextSnake { get; set; } = null;
    public Snake? PreviousSnake { get; set; }= null;
    
    public Position CurrentPosition { get; set; }
    
    public Position? Previous { get; set; }

    public void AddNewPosition(Position position)
    {
        Previous = CurrentPosition;
        
        CurrentPosition = position;
    }
}