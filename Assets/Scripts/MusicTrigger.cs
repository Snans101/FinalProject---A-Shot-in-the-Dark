using UnityEngine;

public class MusicTrigger : MonoBehaviour
{
    private AudioSource music;
    private AudioSource music2;
    private PlayerMove playerMove;
    public bool followPlayer;
    void Start()
    {
        followPlayer = false;
        music = GameObject.Find("MusicPlayer").GetComponent<AudioSource>();
        music2 = GameObject.Find("MusicPlayer2").GetComponent<AudioSource>();
        playerMove = GameObject.Find("Player").GetComponent<PlayerMove>();
    }

    // Update is called once per frame
    void Update()
    {
        if (followPlayer == true)
        {
            transform.position = Vector2.MoveTowards(transform.position, playerMove.playerPos, 4.5f * Time.deltaTime);
        }
        if(Time.timeScale == 0)
        {
            music.Stop();
            music2.Stop();
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player")&&followPlayer==false)
        {
            followPlayer = true;
            music.Stop();
            music2.Play();
        }
        if (collision.CompareTag("BossTrigger"))
        {
            Time.timeScale = 0;
            playerMove.win = true;
        }
    }
}
