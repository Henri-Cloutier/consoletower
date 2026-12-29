using DisplayUtils;

namespace ConsoleTower;
public class Game
{
    private Display? display;
    public void run()
    {
        initUI();
        startGame();
    }
    private void startGame()
    {
        while (true)
        {
            
        }
    }
    private void initUI()
    {
        display = new Display(getScreenScale());
        display.initUI();
        display.drawUI();
    }

    private (int,int) getScreenScale()
    {
        return (Console.WindowWidth - 1,Console.WindowHeight - 1);
    }
}