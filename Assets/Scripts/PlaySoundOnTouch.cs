using UnityEngine;
public class DrumPad : MonoBehaviour
{
    public AudioSource audioSource;
    public float hitThreshold = 0f;   // сила удара, после которой звук включится

    private void Awake()
    {
        
        Rigidbody rb = GetComponent<Rigidbody>();
        rb.isKinematic = true;

        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();
    }

    private void OnCollisionEnter(Collision collision)
    {
        
            audioSource.Play();
        
    }
}





