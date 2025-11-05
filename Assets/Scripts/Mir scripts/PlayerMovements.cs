using UnityEngine;

public class PlayerMovements : MonoBehaviour
{
    public float speed = 5f;
    
    void Update()
    {   
        // Движение влево (A)
        if (Input.GetKey(KeyCode.A))
        {
            transform.position += Vector3.left * speed * Time.deltaTime;
        }
        
        // Движение вправо (D)
        if (Input.GetKey(KeyCode.D))
        {
            transform.position += Vector3.right * speed * Time.deltaTime;
        }

                // Движение вправо (D)
        if (Input.GetKey(KeyCode.W))
        {
            transform.position += Vector3.up * speed * Time.deltaTime;
        }

                // Движение вправо (D)
        if (Input.GetKey(KeyCode.S))
        {
            transform.position += Vector3.down * speed * Time.deltaTime;
        }
    }
}