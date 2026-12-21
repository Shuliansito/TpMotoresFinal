using Cryfine;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerShooting : MonoBehaviour
{
    public static PlayerShooting instance;
    [SerializeField] private InputActionReference Shoot;
    [SerializeField] private InputActionReference Reload;
    [SerializeField] private bool _isReloading;
    [SerializeField] private GameObject _shootingLight;
    [SerializeField] private float _damage = 25f;
    [SerializeField] private float _range = 50f;
    [SerializeField] public int _currentAmmo{get; set;}
    [SerializeField] public int _availableAmmo {get; set;}
    [SerializeField] public int _maxAmmo = 12;
    [SerializeField] private float _fireCooldown = 0.3f;
    [SerializeField] private float _nextFireTime = 0f;
    private Animator _animator;
    private Vector3 _startPosition;
    private Quaternion _startRotation;
    private MouseLook _mouseLook;
    public Camera cam;

    private void OnEnable()
    {
        if (UIManager.instance != null)
        {
            UIManager.instance._isUsingAGun = true;
            UIManager.instance.UpdateAmmoUI(_currentAmmo, _maxAmmo, _availableAmmo);
        }
    }
    private void OnDisable()
    {
        if (UIManager.instance != null) { UIManager.instance._isUsingAGun = false; }
        _shootingLight.SetActive(false);
        transform.localPosition = _startPosition;
        transform.localRotation = _startRotation;
        _isReloading=false;
    }
    private void Update()
    {
        if (_isReloading) return;
        if (Time.timeScale == 0f) return;
        DetectarErrores();
        if (Reload.action.WasPressedThisFrame() && _currentAmmo != _maxAmmo) 
        {
            Debug.Log("Reloading");
            StartReload(); 
        }

        if (Shoot.action.WasPressedThisFrame() && _currentAmmo != 0 && Time.time >= _nextFireTime)
        {
            _nextFireTime = Time.time + _fireCooldown;
            ShootRay();
            ShootingEffects();
            UpdateAmmunition();
        }
    }
    private void Awake()
    {
        _animator = GetComponent<Animator>();
        _mouseLook = cam.GetComponent<MouseLook>();
        _startPosition = transform.localPosition;
        _startRotation = transform.localRotation;
        instance = this;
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
    private void UpdateAmmunition()
    {
        _currentAmmo--;
        _currentAmmo = (int)MathCF.Clamp(_currentAmmo, 0f, _maxAmmo);
        UIManager.instance.UpdateAmmoUI(_currentAmmo, _maxAmmo, _availableAmmo);
    }
    public void AddAmmo(int v)
    {
        _currentAmmo += v;
        _currentAmmo = (int)MathCF.Clamp(_currentAmmo, 0f, _maxAmmo);
        UIManager.instance.UpdateAmmoUI(_currentAmmo, _maxAmmo, _availableAmmo);
    }
    public void AddAvailableAmmo(int v)
    {
        _availableAmmo += v;
        UIManager.instance.UpdateAmmoUI(_currentAmmo, _maxAmmo, _availableAmmo);
    }
    private void ReloadAmmo()
    {
        int oldAmmo=_currentAmmo;
        _currentAmmo +=_availableAmmo;
        _currentAmmo = (int)MathCF.Clamp(_currentAmmo, 0f, _maxAmmo);
        int difference=_currentAmmo - oldAmmo;
        _availableAmmo-=difference;

        UIManager.instance.UpdateAmmoUI(_currentAmmo, _maxAmmo, _availableAmmo);
    }



    private void StartReload()
    {
        if (_isReloading) { return; }
        if (_currentAmmo >= _maxAmmo || _availableAmmo <= 0) { return; }

        _isReloading = true;
        _animator.SetTrigger("Reload");
    }

    public void FinishReload()
    {
        ReloadAmmo();
        _isReloading = false;
    }
}