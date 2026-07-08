using UnityEngine;

public class Dropper : MonoBehaviour
{
    public int timer =3 ;
    public Rigidbody rb;
    public void Start ()
    {
        rb =GetComponent<Rigidbody>();
    }
    public void Update()

    {
        if (Time.time>timer)

        {
            rb.useGravity=true;
        }
    }
}
