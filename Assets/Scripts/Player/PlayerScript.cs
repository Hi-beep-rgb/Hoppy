using Unity.VisualScripting;
using UnityEngine;

public class PlayerScript : MonoBehaviour
{
    [SerializeField] private GameObject character;
    public Rigidbody rb;
    public LayerMask groundLayerMask;
    bool isGrounded;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        groundLayerMask = LayerMask.GetMask("Ground");
    }

    // Update is called once per frame
    void Update()
    {
        if (RayCollisionCheck() == true)
        {
            isGrounded = true;
        }
        else
        {
            isGrounded = false;
        }

        //Camera follow at (+2, 4, -3)
        Vector3 cameraPosition = new(rb.position.x + 2, 4, rb.position.z - 3);

        //Limit camera movement in x axis
        //Only follow the character as it moves to -3 and +3
        //The camera offset is +2 so that's -1 to +5 in the camera x position
        cameraPosition.x = Mathf.Clamp(cameraPosition.x, -1, 5);

        Camera.main.transform.position = cameraPosition;
    }

    public void MoveForward()
    {
        if(isGrounded)
        {
            rb.linearVelocity = new Vector3(0, 5, 1);
            transform.rotation = Quaternion.AngleAxis(0, Vector3.down);
        }

        //print("Has been called");

        //rb.linearVelocity = new Vector3(0, 5, 1);
        //transform.rotation = Quaternion.AngleAxis(0, Vector3.down);

    }

    public void MoveDown()
    {
        if (isGrounded)
        {
            rb.linearVelocity = new Vector3(0, 5, -1);
            transform.rotation = Quaternion.AngleAxis(180, Vector3.down);
        }

        //print("Has been called");

        //rb.linearVelocity = new Vector3(0, 5, -1);
        //transform.rotation = Quaternion.AngleAxis(180, Vector3.down);
    }

    public void MoveLeft()
    {
        if(isGrounded)
        {
            rb.linearVelocity = new Vector3(-1, 5, 0);
            transform.rotation = Quaternion.AngleAxis(90, Vector3.down);
        }

        //print("Has been called");

        //rb.linearVelocity = new Vector3(-1, 5, 0);
        //transform.rotation = Quaternion.AngleAxis(90, Vector3.down);
    }

    public void MoveRight()
    {
        if(isGrounded)
        {
            rb.linearVelocity = new Vector3(1, 5, 0);
            transform.rotation = Quaternion.AngleAxis(-90, Vector3.down);
        }

        //print("Has been called");

        //rb.linearVelocity = new Vector3(1, 5, 0);
        //transform.rotation = Quaternion.AngleAxis(-90, Vector3.down);
    }

    public bool RayCollisionCheck()
    {
        float rayDistance = 0.5f;

        Ray ray = new Ray(transform.position, Vector2.down);
        Debug.DrawRay(ray.origin, ray.direction * rayDistance, Color.white);
        if(Physics.Raycast(ray, out RaycastHit hit, rayDistance, groundLayerMask))
        {
            Debug.Log("Hit: " + hit.collider.gameObject.name);
        }

        return hit.collider;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Vehicle") && character.activeSelf)
        {
            //Hide the character model
            character.SetActive(false);
        }
    }

    public void Reset()
    {
        //Re-enable the character model
        character.SetActive(true);
    }
}
