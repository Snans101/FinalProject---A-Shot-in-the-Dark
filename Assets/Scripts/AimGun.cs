using CodeMonkey.Utils;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class AimGun : MonoBehaviour
{
    public Transform aimTransform;
    private GameObject gun;
    public InputAction shoot;
    private Animator fire;
    private SpriteRenderer playerSprite;
    private SpriteRenderer gunSprite;
    public Transform gunPoint;
    public Vector3 gunPointPos;
    public Material tracerMaterial;
    public bool hitEnemy;
    private SFX sfx;

    private void Awake()
    {

        sfx = GameObject.Find("SFX").GetComponent<SFX>();
        playerSprite = GetComponent<SpriteRenderer>();
        gun = GameObject.Find("Gun");
        gunSprite = GameObject.Find("Gun").GetComponent<SpriteRenderer>();
        fire = gun.GetComponent<Animator>();
        shoot.Enable();
    }
    private void Update()
    {
        if (Time.timeScale != 0)
        {
            gunPointPos = gunPoint.transform.position;
            AimHandler();
            ShootHandler();
        }

    }

    private void AimHandler()
    {
        Vector3 mousePos = UtilsClass.GetMouseWorldPosition();

        Vector3 aimDirection = (mousePos - transform.position).normalized;
        float angle = Mathf.Atan2(aimDirection.y, aimDirection.x) * Mathf.Rad2Deg;
        aimTransform.eulerAngles = new Vector3(0, 0, angle);
        if (angle <= 90 || angle >= -90)
        {
            playerSprite.flipX = true;
            gunSprite.flipY = false;
        }
        if (angle >= 90 || angle <= -90)
        {
            playerSprite.flipX = false;
            gunSprite.flipY = true;
        }
    }


    private void ShootHandler()
    {
        Vector3 mousePos = UtilsClass.GetMouseWorldPosition();
        Vector3 gunTip = gunPoint.transform.position;
        if (shoot.WasPressedThisFrame())
        {
            sfx.shoot();
            fire.SetTrigger("Shoot");
            RaycastHit2D hit = Physics2D.Linecast(gunTip, mousePos);
            if (hit.collider != null && hit.collider.CompareTag("Enemy"))
            {
                Enemy hitEnemy = hit.collider.GetComponentInParent<Enemy>();
                if (hitEnemy != null)
                {
                    hitEnemy.enemyHp = 0;
                }
            }
            Tracer();
        }
    }
    private void Tracer()
    {
        Vector3 mousePos = UtilsClass.GetMouseWorldPosition();
        Vector3 dir = (mousePos -  gunPointPos).normalized;
        float eulerZ = UtilsClass.GetAngleFromVectorFloat(dir) - 90;
        float distance = Vector3.Distance(gunPointPos, mousePos);
        Vector3 tracerSpawn = gunPointPos + dir * distance * .5f;
        World_Mesh worldMesh = World_Mesh.Create(tracerSpawn, eulerZ, 1f, distance, tracerMaterial, null, 10000);

        float timer = .1f;
        FunctionUpdater.Create(() =>
        {
            timer -= Time.deltaTime;
            if (timer <= 0)
            {
                worldMesh.DestroySelf();
                return true;
            }
            return false;
        });
    }
}
