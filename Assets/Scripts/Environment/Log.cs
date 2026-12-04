using UnityEngine;
using UnityEngine.TextCore.Text;

public class Log : MonoBehaviour
{
    [SerializeField] private GameObject character;
    [SerializeField] private GameObject log;

    public float moveSpeed = 5f;
    public bool moveRight = true;

    // Update is called once per frame
    void Update()
    {
        Vector3 pos = transform.localPosition;

        if(moveRight)
        {
            //Moving right
            pos += Vector3.right * moveSpeed * Time.deltaTime;

            if (pos.x >= 15)
            {
                pos.x = -15;
            }
        }
        else
        {
            //Moving left
            pos += Vector3.left * moveSpeed * Time.deltaTime;

            if (pos.x <= -15)
            {
                pos.x = 15;
            }
        }

        transform.localPosition = pos;
    }

    void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.CompareTag("Player"))
        {
            character.transform.SetParent(log.transform, true);
            Debug.Log("Collision is true");
        }
    }
    void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            transform.DetachChildren();
            
            //character.transform.SetParent(log.transform, false);
            Debug.Log("Collision is false");
        }
    }
}
