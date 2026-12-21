using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class AmmoConsumable : MonoBehaviour
{
    [SerializeField] int _minDrop;
    [SerializeField] int _maxDrop;
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerShooting.instance.AddAvailableAmmo(Random.Range(_minDrop, _maxDrop));
            AudioManager.instancia.ReproduceSound("ammo_pickup");
            Destroy(gameObject);
        }

    }
}
