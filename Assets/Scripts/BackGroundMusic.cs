using System;
using UnityEngine;

public class BackGroundMusic : MonoBehaviour
{
    public int selectIndex;
    public int score;
    public bool isMute;
    public AudioSource backgroundMusic;
    public AudioClip buttonSound;
    public AudioClip jumpSound;
    public AudioClip coinSound;
    public AudioClip hitSound;
    public AudioClip loseSound;

    public void PlayJumpSound()
    {
        if (!isMute)
        {
            backgroundMusic.PlayOneShot(jumpSound, 0.1f);
        }
    }

    public void PlayCoinSound()
    {
        if (!isMute)
        {
            backgroundMusic.PlayOneShot(coinSound);
        }
    }

    public void PlayHitSound()
    {
        if (!isMute)
        {
            backgroundMusic.PlayOneShot(hitSound);
        }
    }

    public void PlayLoseSound()
    {
        if (!isMute)
        {
            backgroundMusic.PlayOneShot(loseSound, 0.5f);
        }
    }

    public void PlayButtonSound()
    {
        if (!isMute)
        {
            backgroundMusic.PlayOneShot(buttonSound);
        }
    }
    
    private void Start()
    {
        GameObject[] goj = GameObject.FindGameObjectsWithTag("BackGroundMusic");
        if (goj.Length > 1)
        {
            Destroy(gameObject);
        }
        else
        {
            DontDestroyOnLoad(gameObject);
        }

        score = Convert.ToInt32(SaveSystem.LoadScore());
        backgroundMusic = GetComponent<AudioSource>();
    }
}
