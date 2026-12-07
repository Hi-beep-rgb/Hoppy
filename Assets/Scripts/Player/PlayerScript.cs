using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerScript : MonoBehaviour
{
    #region Variables
    [SerializeField] private GameObject character;
    [SerializeField] private AudioSource clip;
    [SerializeField] private GameObject gameOverPanel;
    public AudioClip jumpClip;
    public AudioClip deathClip;
    public GameObject respawnPoint;
    public Rigidbody rb;
    public LayerMask groundLayerMask;
    bool isGrounded;
    public int health = 4;
    [SerializeField] private GameObject lives1;
    [SerializeField] private GameObject lives2;
    [SerializeField] private GameObject lives3;
    [SerializeField] private GameObject lives4;
    [SerializeField] private GameObject trophy1;
    [SerializeField] private GameObject trophy2;
    [SerializeField] private GameObject trophy3;
    [SerializeField] private GameObject trophy4;
    #endregion

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        groundLayerMask = LayerMask.GetMask("Ground");
    }

    // Update is called once per frame
    void Update()
    {
        #region Raycast Collision Check
        if (RayCollisionCheck() == true)
        {
            isGrounded = true;
        }
        else
        {
            isGrounded = false;
        }
        #endregion

        #region Camera position and movement lock
        //Camera follow at (+2, 4, -3)
        Vector3 cameraPosition = new(rb.position.x + 2, 4, rb.position.z - 3);

        //Limit camera movement in x axis
        //Only follow the character as it moves to -3 and +3
        //The camera offset is +2 so that's -1 to +5 in the camera x position
        cameraPosition.x = Mathf.Clamp(cameraPosition.x, -1, 5);

        Camera.main.transform.position = cameraPosition;
        #endregion

        #region Lives
        if (health <= 0)
        {
            GameOver();
        }

        if(health == 4)
        {
            lives4.SetActive(true);
            lives1.SetActive(false);
        }
        if (health == 3)
        {
            lives4.SetActive(false);
            lives3.SetActive(true);
        }
        if (health == 2)
        {
            lives3.SetActive(false);
            lives2.SetActive(true);
        }
        if (health == 1)
        {
            lives2.SetActive(false);
            lives1.SetActive(true);
        }
        if (health == 0)
        {
            lives1.SetActive(false);
        }
        #endregion

        //Debug.Log(health);
    }

    #region Movement Methods
    public void MoveForward()
    {
        if(isGrounded)
        {
            rb.linearVelocity = new Vector3(0, 5, 1);
            transform.rotation = Quaternion.AngleAxis(0, Vector3.down);

            //clip.Play(0);
            clip.PlayOneShot(jumpClip, 1f);
        }
    }

    public void MoveDown()
    {
        if (isGrounded)
        {
            rb.linearVelocity = new Vector3(0, 5, -1);
            transform.rotation = Quaternion.AngleAxis(180, Vector3.down);

            //clip.Play(0);
            clip.PlayOneShot(jumpClip, 1f);
        }
    }

    public void MoveLeft()
    {
        if(isGrounded)
        {
            rb.linearVelocity = new Vector3(-1, 5, 0);
            transform.rotation = Quaternion.AngleAxis(90, Vector3.down);

            //clip.Play(0);
            clip.PlayOneShot(jumpClip, 1f);
        }
    }

    public void MoveRight()
    {
        if(isGrounded)
        {
            rb.linearVelocity = new Vector3(1, 5, 0);
            transform.rotation = Quaternion.AngleAxis(-90, Vector3.down);

            //clip.Play(0);
            clip.PlayOneShot(jumpClip, 1f);
        }
    }
    #endregion

    void GameOver()
    {
        health = 4;
        gameOverPanel.SetActive(true);
        Time.timeScale = 0;
    }

    public bool RayCollisionCheck()
    {
        float rayDistance = 0.5f;

        Ray ray = new Ray(transform.position, Vector2.down);
        Debug.DrawRay(ray.origin, ray.direction * rayDistance, Color.white);
        if(Physics.Raycast(ray, out RaycastHit hit, rayDistance, groundLayerMask))
        {
            //Debug.Log("Hit: " + hit.collider.gameObject.name);
        }

        return hit.collider;
    }

    private void OnCollisionEnter(Collision collision)
    {
        //Debug.Log(collision.collider);

        if (collision.gameObject.CompareTag("Vehicle") || collision.gameObject.CompareTag("River"))
        {
            health = health - 1;
            character.transform.position = respawnPoint.transform.position;

            clip.PlayOneShot(deathClip, 0.5f);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        #region Activating the Trophies
        if (other.gameObject.CompareTag("End1"))
        {
            character.transform.position = respawnPoint.transform.position;

            trophy1.SetActive(true);
        }

        if (other.gameObject.CompareTag("End2"))
        {
            character.transform.position = respawnPoint.transform.position;

            trophy1.SetActive(true);
        }

        if (other.gameObject.CompareTag("End3"))
        {
            character.transform.position = respawnPoint.transform.position;

            trophy1.SetActive(true);
        }

        if (other.gameObject.CompareTag("End4"))
        {
            character.transform.position = respawnPoint.transform.position;

            trophy1.SetActive(true);
        }
        #endregion
    }
}
