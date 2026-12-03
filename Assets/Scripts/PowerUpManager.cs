using UnityEngine;

public class PowerUpManager : MonoBehaviour
{
    public GameObject multiBallPowerUp;

    public void DropPowerUp(Vector2 position)
    {
        int chance = Random.Range(0, 100);

        if (chance < 15)
        {
            Instantiate(multiBallPowerUp, position, Quaternion.identity);
        }
    }
}
