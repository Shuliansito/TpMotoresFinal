using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnergyConsumable : MonoBehaviour
{
    [SerializeField] int _minDrop;
    [SerializeField] int _maxDrop;
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerMovement _pm = other.GetComponent<PlayerMovement>();
            _pm.playerClass.UpdateStamina((float)Random.Range(_minDrop,_maxDrop));
            AudioManager.instancia.ReproduceSound("energy_pickup");
            Destroy(gameObject);
        }
        
    }
}
