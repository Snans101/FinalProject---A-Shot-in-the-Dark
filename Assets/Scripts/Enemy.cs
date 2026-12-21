
using Unity.VisualScripting;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    public AimGun aimGun;
    public float enemyHp = 3;
    private PlayerMove playerMove;
    private float chaseSpeed;
    private Shake shake;
    private SFX sfx;
    private UI ui;

    void Start()
    {
        ui = GameObject.Find("GameplayUI").GetComponent<UI>();
        sfx = GameObject.Find("SFX").GetComponent<SFX>();
        shake = GameObject.Find("Main Camera").GetComponent<Shake>();
        chaseSpeed = Random.Range(2f, 5f);
        playerMove = GameObject.Find("Player").GetComponent<PlayerMove>();
        aimGun = GameObject.Find("Player").GetComponent<AimGun>();
    }

    // Update is called once per frame
    private void FixedUpdate()
    {
        transform.position = Vector2.MoveTowards(transform.position, playerMove.playerPos, chaseSpeed * Time.deltaTime);
    }
    void Update()
    {
        if (enemyHp == 0)
        {
            Destroy(gameObject);
            playerMove.score++;
        }
        


    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            playerMove.health--;
            StartCoroutine(shake.shake());
            sfx.hurt();
            
        }
    }
    
}
