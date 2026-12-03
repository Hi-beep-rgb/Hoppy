using UnityEngine;

public class Car : MonoBehaviour
{
    public float moveSpeed = 5f;
    public bool moveRight = false;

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
}
