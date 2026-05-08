using UnityEngine;

public class CoinRollOff : MonoBehaviour
{
    private Rigidbody rb;
    private int hitCount = 0;
    private bool rolling = false;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.name == "BouncingPlatform" && !rolling)
        {
            hitCount++;

            if (hitCount == 2)
            {
                rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
                rb.AddForce(Vector3.right * 0.8f, ForceMode.Impulse);

                rolling = true; 
            }
        }
    }
}