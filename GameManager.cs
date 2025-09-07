using UnityEngine;

public class GameManager : MonoBehaviour
{
    public GameObject[] balls; // Tableau contenant toutes les balles

    void Update()
    {
        if (AllBallsPlaced())
        {
            Debug.Log("🎉 Puzzle Complété !");
            WinGame();
        }
    }

    // Vérifie si toutes les balles sont placées sur leurs sols
    bool AllBallsPlaced()
    {
        foreach (GameObject ball in balls)
        {
            if (ball.GetComponent<Collider>().enabled) // Si une balle n'est pas verrouillée
                return false;
        }
        return true;
    }

    void WinGame()
    {
        Debug.Log("Bravo ! Puzzle terminé !");
        // Tu peux ici ajouter des animations, sons, ou changer de scène
    }
}
