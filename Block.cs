using System.Drawing;

namespace SnakeGame;

public class Block
{
    public Color Color { get; set; }
    public string Side { get; set; }
    public Snake Snake { get; set; }
}