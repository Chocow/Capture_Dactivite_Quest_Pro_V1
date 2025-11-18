using System.Collections;
using UnityEngine;

public class TargetManager : MonoBehaviour
{
    [SerializeField]
    GameManager gameManager;


    private void OnTriggerEnter(Collider other)
    {

        if (other.CompareTag("Laser"))
        {
            GameManager.Instance.AddScore(1);
            StartCoroutine(EnableDisableCoroutine());

        }
    }

    IEnumerator EnableDisableCoroutine()
    {
        foreach(var child in gameObject.GetComponentsInChildren<MeshRenderer>())
        {
            child.enabled = false;
        }
        yield return new WaitForSeconds(2f);
        foreach (var child in gameObject.GetComponentsInChildren<MeshRenderer>())
        {
            child.enabled = true;
        }
    }
}
