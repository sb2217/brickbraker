using UnityEngine;

public class LevelGenerator : MonoBehaviour
{
    public GameObject redBrick;
    public GameObject blueBrick;
    public GameObject greyBrick;

    public int rows = 5;
    public int columns = 11;

    public float startY = 3.5f;
    public float gapX = 1.5f;
    public float gapY = 0.7f;

    public void GenerateLevel(int level)
    {
        int brickChance = Mathf.Min(55 + level, 85);
        int halfColumns = (columns + 1) / 2;
        int destructibleBricks = 0;

        for (int row = 0; row < rows; row++)
        {
            for (int column = 0; column < halfColumns; column++)
            {
                if (Random.Range(0, 100) >= brickChance)
                {
                    continue;
                }

                if (CreateBrick(row, column, level))
                {
                    destructibleBricks++;
                }

                int mirrorColumn = columns - column - 1;

                if (mirrorColumn != column && CreateBrick(row, mirrorColumn, level))
                {
                    destructibleBricks++;
                }
            }
        }

        if (destructibleBricks == 0)
        {
            Instantiate(redBrick, new Vector2(0f, startY + gapY), Quaternion.identity);
        }
    }

    bool CreateBrick(int row, int column, int level)
    {
        float startX = -(columns - 1) * gapX / 2f;
        Vector2 position = new Vector2(startX + column * gapX, startY - row * gapY);
        GameObject brick = ChooseBrick(level);
        Instantiate(brick, position, Quaternion.identity);
        return !brick.CompareTag("Grey");
    }

    GameObject ChooseBrick(int level)
    {
        int chance = Random.Range(0, 100);

        if (level <= 10)
        {
            return redBrick;
        }

        if (level <= 20)
        {
            return chance < 65 ? redBrick : blueBrick;
        }

        if (level <= 30)
        {
            return chance < 40 ? redBrick : blueBrick;
        }

        if (chance < 35)
        {
            return redBrick;
        }

        if (chance < 95)
        {
            return blueBrick;
        }

        return greyBrick;
    }
}
