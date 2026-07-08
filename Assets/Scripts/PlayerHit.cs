 using UnityEngine;

public class PlayerHit : MonoBehaviour
{
    private int hitCount = 0;
    private Rigidbody rb;
    private Move moveScript;
    public GameObject gameOverUI;
    public AudioClip gameOverSound;
    private AudioSource audioSource;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        moveScript = GetComponent<Move>();
        audioSource = GetComponent<AudioSource>();
    }
    private void OnCollisionEnter(Collision Collision)

{
    hitCount +=1;
    Debug.Log("Player hasCollided" + hitCount + "times");

   if(Collision.gameObject.CompareTag("Obstacle"))
        {
         ChangColor(Collision.gameObject, Color.black); 
          GameOver();
        }

}
    private void ChangColor(GameObject gameObject, Color color)
    {
             MeshRenderer meshRenderer = gameObject.GetComponent<MeshRenderer>();
             Material material = meshRenderer.material;
             material.color = color; 
    }
    private bool GameOver()
    {
        rb.constraints= RigidbodyConstraints.None;
         rb.useGravity = true;
         moveScript.enabled = false; 

         gameOverUI.SetActive(true);
         audioSource.PlayOneShot(gameOverSound);
         return true;
    }
}