using UnityEngine;

public class TurnManager : MonoBehaviour
{
    public static TurnManager Instance;

    public enum Turn
    {
        Enemy,
        Player
    }

    public Turn currentTurn = Turn.Enemy;

    private void Awake()
    {
        Instance = this;
    }

    public void EndTurn()
    {
        if (currentTurn == Turn.Enemy)
        {
            currentTurn = Turn.Player;
        }
        else
        {
            currentTurn = Turn.Enemy;
        }
    }
}