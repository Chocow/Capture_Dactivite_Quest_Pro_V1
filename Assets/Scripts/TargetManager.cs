using UnityEngine;

public class TargetManager : MonoBehaviour
{
    [SerializeField]
    GameManager gameManager;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Laser"))
        {
            gameManager.AddScore(1);
        }
    }
}
