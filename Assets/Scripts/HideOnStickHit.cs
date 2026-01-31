using UnityEngine;

public class HidePosterOnHit : MonoBehaviour
{
    [SerializeField] private GameObject targetToHide; 

    private void Awake()
    {
        if (targetToHide == null)
            targetToHide = gameObject;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.attachedRigidbody == null) return;

        targetToHide.SetActive(false);
    }
}

