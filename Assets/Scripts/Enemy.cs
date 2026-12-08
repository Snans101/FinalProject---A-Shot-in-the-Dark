using UnityEngine;

public class Enemy : MonoBehaviour
{
    public AimGun aimGun;
    public float enemyHp = 15;
    void Start()
    {
        aimGun = GameObject.Find("Player").GetComponent<AimGun>();
    }

    // Update is called once per frame
    void Update()
    {
        if (aimGun.hitEnemy == true)
        {
            enemyHp -= 3;
            aimGun.hitEnemy = false;
        }
        if (enemyHp <= 0)
        {
            Destroy(gameObject);
        }
    }
}
