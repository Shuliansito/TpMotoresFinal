using UnityEngine;

public class ZombieHealth : MonoBehaviour
{
    [SerializeField] private float _health = 100f; 
    [SerializeField] public bool _invulnerable=false;

    public float GetHealth() {  return _health; }
    public void TakeDamage(float amount)
    {
        if (_invulnerable) return;
        _health -= amount;

        if (_health <= 0f)
        {
            ZombieLoot.Instance.DropItem(transform);
            Destroy(gameObject);
        }
    }
}
