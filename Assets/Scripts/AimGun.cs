using UnityEngine;
using CodeMonkey.Utils;
using UnityEngine.InputSystem;

public class AimGun : MonoBehaviour
{
    public Transform aimTransform;
    private GameObject gun;
    public InputAction shoot;
    private Animator fire;
    private SpriteRenderer playerSprite;
    private SpriteRenderer gunSprite;

    private void Awake()
    {
        playerSprite = GetComponent<SpriteRenderer>();
        gun = GameObject.Find("Gun");
        gunSprite = GameObject.Find("Gun").GetComponent<SpriteRenderer>();
        fire = gun.GetComponent<Animator>();
        shoot.Enable();
    }
    private void Update()
    {
        AimHandler();
        ShootHandler();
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
        if (shoot.WasPressedThisFrame())
        {
            fire.SetTrigger("Shoot");
        }
    }
}
