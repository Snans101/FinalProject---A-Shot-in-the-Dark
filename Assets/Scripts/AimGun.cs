using UnityEngine;
using CodeMonkey.Utils;
using UnityEngine.InputSystem;

public class AimGun : MonoBehaviour
{
    public Transform aimTransform;
    private GameObject gun;
    public InputAction shoot;
    private Animator fire;

    private void Awake()
    {
        gun = GameObject.Find("Gun");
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
    }

    private void ShootHandler()
    {
        if (shoot.WasPressedThisFrame())
        {
            fire.SetTrigger("Shoot");
        }
    }
}
