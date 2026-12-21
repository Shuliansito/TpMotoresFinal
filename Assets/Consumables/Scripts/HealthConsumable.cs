using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HealthConsumable : MonoBehaviour
{
    [SerializeField] int _minDrop;
    [SerializeField] int _maxDrop;
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerMovement _pm = other.GetComponent<PlayerMovement>();
            _pm.playerClass.Healing((float)Random.Range(_minDrop, _maxDrop));
            AudioManager.instancia.ReproduceSound("health_pickup");
            Destroy(gameObject);

        }

    }
}
