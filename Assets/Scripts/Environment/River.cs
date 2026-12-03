using UnityEngine;
using UnityEngine.TextCore.Text;

public class River : MonoBehaviour
{
    [SerializeField] private GameObject character;
    public GameObject respawnPoint;

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            character.transform.position = respawnPoint.transform.position;
        }
    }
}
