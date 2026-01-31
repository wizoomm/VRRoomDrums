using UnityEngine;
using TMPro;

public class PosterMusicUI : MonoBehaviour
{
    [Header("Audio")]
    public AudioSource audioSource;

    [Header("UI")]
    public GameObject panelRoot;
    public TMP_Text songTitleText;

    [Header("Config")]
    public string songTitle;

    private bool wasPlaying;

    private void Start()
    {
        panelRoot.SetActive(false);
        songTitleText.text = songTitle;
    }

    private void Update()
    {
        if (audioSource.isPlaying && !wasPlaying)
        {
            panelRoot.SetActive(true);
            wasPlaying = true;
        }

        if (!audioSource.isPlaying && wasPlaying)
        {
            panelRoot.SetActive(false);
            wasPlaying = false;
        }
    }
}


