using UnityEngine;

public class FinishTrigger : MonoBehaviour
{
public GameObject finishUI;
public AudioClip finishSound;
private AudioSource audioSource;

public void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

private void OnTriggerEnter(Collider other)
{
if(other.CompareTag("Player"))
{
finishUI.SetActive(true);
audioSource.PlayOneShot(finishSound);

Move move = other.GetComponent<Move>();

if(move != null)
{
move.enabled = false;
}
}
}
}