using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(AudioSource))]
public class Music : MonoBehaviour
{
    AudioSource audioSource;
    bool autoNext;
    bool play;
    [SerializeField] AudioClip[] clips;
    [SerializeField] TextMeshProUGUI currentSongName;
    int currentSong = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.clip = clips[0];
    }
    private void Update()
    {
        if (autoNext)
        {
            AutoNext();
        }

        if (!audioSource.isPlaying && play) audioSource.Play();
        else if (!play) audioSource.Stop();

        PlaySong();
    }
    void PlaySong()
    {
        if (currentSong > clips.Length - 1) currentSong = 0;
        else if (currentSong < 0) currentSong = clips.Length - 1;

        audioSource.clip = clips[currentSong];
        SongName();
    }

    public void OnMusicToggle(InputValue value)
    {
        if (value.isPressed)
        {
            play = !play;
            SongName();
        }
    }

    public void OnAutoNext(InputValue value)
    {
        if (value.isPressed)
        {
            autoNext = !autoNext;
        }
    }

    void AutoNext()
    {
        if (!audioSource.isPlaying)
        {
            currentSong++;
        }
    }

    public void OnChangeSong(InputValue value)
    {
        float v = value.Get<float>();
        if (v > 0)
        {
            currentSong++;
        }
        else if (v < 0)
        {
            currentSong--;
        }
    }

    void SongName()
    {
        currentSongName.gameObject.SetActive(play);
        currentSongName.text = audioSource.clip.ToString();
        currentSongName.color = autoNext ? Color.red : Color.blue;
    }
}
