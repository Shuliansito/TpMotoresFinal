using Cryfine;
using CryFine;
using UnityEngine;

public class ZombieGrabberLogic : MonoBehaviour
{
    [SerializeField] private float _grabbingDistance = 10f;
    [SerializeField] private float _grabbingForce = 6f;
    [SerializeField] private float _stopDistance = 1.5f;
    [SerializeField] private float _releaseCooldown = 5f;
    [SerializeField] private bool _isGrabbing;

    private PlayerMovement _player;
    private float _cooldownTimer;
    private QTEMash _qte;
    private ZombieHealth _zombieHealth;

    public bool IsGrabbing => _isGrabbing;

    private void Start()
    {
        _player = FindObjectOfType<PlayerMovement>();
        _qte = FindObjectOfType<QTEMash>();
        _zombieHealth = GetComponent<ZombieHealth>();

        _zombieHealth._invulnerable = true;
    }

    private void OnDrawGizmos()
    {
        UtilityCF.DrawRangeSphere(UtilityCF.GetCenter(transform), _grabbingDistance, Color.green);
        UtilityCF.DrawRangeSphere(UtilityCF.GetCenter(transform), _stopDistance, Color.cyan);
    }

    private void Update()
    {
        if (_player == null || Time.timeScale == 0f) { return; }

        if (_cooldownTimer > 0f) { _cooldownTimer -= Time.deltaTime; }

        if (_isGrabbing || _cooldownTimer > 0f) { return; }

        if (PlayerIsInRange())
        {
            _isGrabbing = true;
            _qte.Begin(this);
        }
    }

    private void FixedUpdate()
    {
        if (!_isGrabbing || _player == null) { return; }

        Vector3 playerCenter = UtilityCF.GetCenter(_player.transform);
        Vector3 enemyCenter = UtilityCF.GetCenter(transform);

        Vector3 direction = enemyCenter - playerCenter;
        direction.y = 0f;

        if (direction.magnitude <= _stopDistance) { return; }

        Rigidbody rb = _player.rb;
        rb.MovePosition(rb.position + direction.normalized * _grabbingForce * Time.fixedDeltaTime);
    }

    private bool PlayerIsInRange()
    {
        Vector3 a = UtilityCF.GetCenter(_player.transform);
        Vector3 b = UtilityCF.GetCenter(transform);

        return MathCF.DisSqr3D(a.x, a.y, a.z, b.x, b.y, b.z) <= _grabbingDistance * _grabbingDistance;
    }

    [ContextMenu("Release")]
    public void Release()
    {
        _isGrabbing = false;
        _cooldownTimer = _releaseCooldown;
        _zombieHealth._invulnerable = false;
    }
}