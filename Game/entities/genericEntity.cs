namespace Entities;

public abstract class GenericEntity
{
    protected (int x, int y) position;
    protected char[,] visual = new char[1,1] {{'#'}};

    public abstract (char[,] visual, (int x, int y) position) move();

}