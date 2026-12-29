using System.ComponentModel.Design;

namespace DisplayUtils;

class Display
{
    public static Dictionary<string,(ConsoleColor backgroundColor,ConsoleColor foregroundColor)> colors = new();

    private (char character,(ConsoleColor backgroundColor, ConsoleColor foregroundColor) color)[,] charGrid;

    int width;
    int height;

    public Display((int width,int height) size)
    {
        this.width=size.width;
        this.height=size.height;
        charGrid = new (char,(ConsoleColor backgroundColor, ConsoleColor foregroundColor))[size.width - 2,size.height - 2];
        initColors();
    }
    private void initColors()
    {
        colors.Add("default",(ConsoleColor.Black,ConsoleColor.White));
        colors.Add("wall",(ConsoleColor.White,ConsoleColor.Black));
        colors.Add("player", (ConsoleColor.Black, ConsoleColor.Green));
    }
    public void initUI()
    {
        Console.CursorVisible = false;
        Console.Clear();
    }
    public void drawUI()
    {
        (int,int)[] corners = [(0,0),(width,0),(0,height),(width,height)];
        //draws the corners
        Console.BackgroundColor = ConsoleColor.White;
        foreach((int,int) corner in corners)
        {
            ConsoleUtils.writeLoc('#',colors["wall"],corner);
        }
        //draws walls
        //horizontal
        for(int i = 1; i < width; i++)
        {
            ConsoleUtils.writeLoc('-',colors["wall"],(i,0));
            ConsoleUtils.writeLoc('-',colors["wall"],(i,height));
        }
        //vertical
        for(int i = 1; i < height; i++)
        {
            ConsoleUtils.writeLoc('|',colors["wall"],(0,i));
            ConsoleUtils.writeLoc('|',colors["wall"],(width,i));
        }
    }

    public void setGrid((char,(ConsoleColor backgroundColor, ConsoleColor foregroundColor))[,] newGrid)
    { //TODO test this
        for(int i = 0; i < charGrid.GetLength(1); i++)
            for(int j = 0; j < charGrid.GetLength(0); j++)
                if(charGrid[i,j] != newGrid[i, j])
                {
                    charGrid[i,j] = newGrid[i,j];
                    ConsoleUtils.writeLoc(charGrid[i,j].character, charGrid[i,j].color, (i,j));
                }

    }

}