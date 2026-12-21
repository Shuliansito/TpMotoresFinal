using CryFine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ZombieLoot : MonoBehaviour
{
    public static ZombieLoot Instance;
    [SerializeField] private enum ZombieDrop { Healing, Ammo, Stamina }
    [SerializeField] private enum ZombieType { Basic, Grabber, Runner, Tank }
    [SerializeField] private GameObject HealingPrefab, AmmoPrefab, StaminaPrefab;


    void Awake()
    {
        Instance = this;
    }
    private ZombieType GetZombieType(string zombieName)
    {
        if (zombieName.StartsWith("Enemy_Grabber")) return ZombieType.Grabber;
        if (zombieName.StartsWith("Enemy_Runner")) return ZombieType.Runner;
        if (zombieName.StartsWith("Enemy_Tank")) return ZombieType.Tank;
        return ZombieType.Basic;
    }

    public void DropItem(Transform zombie)
    {
        switch (GetZombieType(zombie.name))
        {
            case ZombieType.Basic:
                SelectDrop(zombie, 2);
                break;
            case ZombieType.Grabber:
                SelectDrop(zombie, 4);
                break;
            case ZombieType.Runner:
                SelectDrop(zombie, 3);
                break;
            case ZombieType.Tank:
                SelectDrop(zombie, 3);
                break;
        }
    }

    void SelectDrop(Transform zombie, int maxDrops)
    {
        int amount = Random.Range(1, maxDrops + 1);
        Vector3 position = UtilityCF.GetCenter(zombie);

        for (int i = 0; i < amount; i++)
        {
            ZombieDrop drop = (ZombieDrop)Random.Range(0, 3);
            GameObject prefab = null;

            switch (drop)
            {
                case ZombieDrop.Healing:
                    prefab = HealingPrefab;
                    break;
                case ZombieDrop.Ammo:
                    prefab = AmmoPrefab;
                    break;
                case ZombieDrop.Stamina:
                    prefab = StaminaPrefab;
                    break;
            }

            if (prefab != null)
            {
                Instantiate(prefab, position + Vector3.up * 0.5f, Quaternion.identity);
            }
        }
    }
}
