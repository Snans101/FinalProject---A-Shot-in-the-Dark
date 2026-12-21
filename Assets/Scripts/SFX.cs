using UnityEngine;

public class SFX : MonoBehaviour
{
    public AudioSource doorNoise;
    public AudioSource hurtNoise;
    public AudioSource gunNoise;
    public AudioSource keyNoise;
    public AudioSource winNoise;
    public AudioSource loseNoise;
    public void door()
    {
        doorNoise.Play();
    }
    public void hurt()
    {
        hurtNoise.Play();
    }
    public void shoot()
    {
        gunNoise.Play();
    }
    public void key()
    {
        keyNoise.Play();
    }
    public void win()
    {
        winNoise.Play();
    }
    public void lose()
    {
        loseNoise.Play();
    }
}
