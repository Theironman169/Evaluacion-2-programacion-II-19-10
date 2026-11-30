using UnityEngine;

public class Itemsound : MonoBehaviour
{
    [Header("Sound Settings")]
    public AudioSource sfxSource;
    public AudioClip itemsound;

    public void PlayItemSound()
    {
        if (sfxSource != null && itemsound != null)
        {
            sfxSource.PlayOneShot(itemsound);
        }
    }
}
