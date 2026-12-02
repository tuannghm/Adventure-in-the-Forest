using System.Collections;
using UnityEngine;

public class Sound_Controller : MonoBehaviour
{
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private float delayTime;


    public void Start()
    {
        StartCoroutine(PlaySound());
    }

    public IEnumerator PlaySound()
    {
        while (true)
        {
            audioSource.Play();
            yield return new WaitWhile(() => audioSource.isPlaying);

            yield return new WaitForSeconds(delayTime);
        }
    }
}
