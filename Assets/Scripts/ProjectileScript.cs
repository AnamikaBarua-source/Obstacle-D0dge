using UnityEngine;

public class ProjectileScript : MonoBehaviour
{
    public Transform player;
    public float speed;
    private Vector3 playerPosition;
    public AudioClip destroySound;
    private AudioSource audioSource;

    private void Awake()
    {
        gameObject.SetActive(false);
    }
    private void Start()

    {
        audioSource = GetComponent<AudioSource>();
        playerPosition =player.position;
    }

    private void Update()
    {
       transform.position = Vector3.MoveTowards(transform.position, playerPosition, speed * Time.deltaTime);
    }
    private void OnCollisionEnter(Collision collision)
    {
        Debug.Log("Hit Something : " + collision.gameObject.name);

        if(collision.gameObject.CompareTag("Player"))
        { 
            Debug.Log("Destroyinh projectile");
            audioSource.PlayOneShot(destroySound);;
            Destroy(gameObject, 0.2f);
        }
    }
}
