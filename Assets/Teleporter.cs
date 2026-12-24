using UnityEngine;

public class Teleporter : MonoBehaviour
{
    void Start()
    {
        FinishGame.SetActive(false);

    }
    [SerializeField] private GameObject FinishGame;
    private void setActiveFinishGame(Collider2D other)
    {
        if (other.CompareTag("areaForFinishGame"))
        {
            FinishGame.SetActive(true);
        }
    }
}
