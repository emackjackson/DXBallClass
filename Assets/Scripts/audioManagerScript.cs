using UnityEngine;

public class audioManagerScript : MonoBehaviour
{
    [SerializeField] AudioSource musicSource;
    [SerializeField] AudioSource sfxSource;
    public AudioClip backgroundMusic;
    public AudioClip stumbleSound;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        musicSource.clip = backgroundMusic;
        musicSource.Play();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void PlaySXF(AudioClip clip)
    {
        sfxSource.PlayOneShot(clip);
    }
}
