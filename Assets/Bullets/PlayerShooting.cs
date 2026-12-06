using Cryfine;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerShooting : MonoBehaviour
{
    [SerializeField] private InputActionReference Shoot;
    [SerializeField] private GameObject _shootingLight;
    [SerializeField] private float _damage = 25f;
    [SerializeField] private float _range = 50f;
    [SerializeField] private float _fireCooldown = 0.3f;
    [SerializeField] private float _nextFireTime = 0f;
    private Animator _animator;
    private Vector3 _startPosition;
    private Quaternion _startRotation;
    private MouseLook _mouseLook;
    public Camera cam;

    private void OnEnable()
    {
        if (UIManager.instance != null) { UIManager.instance._isUsingAGun = true; }
    }

    private void OnDisable()
    {
        if (UIManager.instance != null) { UIManager.instance._isUsingAGun = false; }
        _shootingLight.SetActive(false);
        transform.localPosition = _startPosition;
        transform.localRotation = _startRotation;
    }

    private void Update()
    {
        if (Time.timeScale == 0f) return;
        DetectarErrores();

        if (Shoot.action.WasPressedThisFrame() && Time.time >= _nextFireTime)
        {
            _nextFireTime = Time.time + _fireCooldown;
            ShootRay();
            ShootingEffects();
        }
    }
    private void Awake()
    {
        _animator = GetComponent<Animator>();
        _mouseLook = cam.GetComponent<MouseLook>();
        _startPosition = transform.localPosition;
        _startRotation = transform.localRotation;
    }

    private void ShootRay()
    {
        Ray ray = cam.ViewportPointToRay(new Vector3(.5f, .5f, 0));

        if (Physics.Raycast(ray, out RaycastHit hit, _range))
        {
            DebugCF.DrawDistance(ray.origin, hit.point, Color.red, 1f);

            ZombieHealth zombie = hit.collider.GetComponentInParent<ZombieHealth>();

            if (zombie != null)
            {
                zombie.TakeDamage(_damage);
                Debug.Log(zombie.GetHealth());
            }
        }
        else
        {
            DebugCF.DrawDistance(ray.origin, ray.origin + ray.direction * _range, Color.yellow, 1f);
        }
    }

    private void ShootingEffects()
    {
        _mouseLook.AddRotationX(-5f);
        AudioManager.instancia.ReproduceSound("shoot_fired");
        _shootingLight.SetActive(true);
        Invoke(nameof(HideLight), 0.1f);
        _animator.SetTrigger("Shoot");
    }

    private void HideLight()
    {
        _shootingLight.SetActive(false);
    }

    private void DetectarErrores()
    {
        if (Shoot == null) { Debug.LogError("'Shoot' Input reference not found"); }
        if (cam == null) { Debug.LogError("'cam' Camera not found"); }
    }
}   