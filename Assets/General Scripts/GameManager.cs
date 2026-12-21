using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.InputSystem;

[System.Serializable]
public class SaveData
{
    public float health;
    public float ammo;
    public float availableAmmo;
    public Vector3 position;
    public bool[] artifacts;
}

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    [SerializeField]
    private GameObject player;
    [SerializeField]
    private PlayerMovement pm;
    private DebugTool dt;
    private static bool creado;

    private string SavePath => Path.Combine(Application.persistentDataPath, "save.txt");

    private void Awake()
    {
        instance = this;
        InputSystem.settings.maxEventBytesPerUpdate = 0;
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = 120;
        ArtifactPickup.Collected = 0;
    }

    private void Start()
    {
        pm = player.GetComponent<PlayerMovement>();
        dt = player.GetComponent<DebugTool>();

        if (!LoadGame()) { StartGame(); }
    }

    private void Update()
    {
        if (pm.PlayerHealth <= 0) { pm.playerClass.ResetStats(); dt.KillAllZombies(); StartGame(); }

        if (Keyboard.current != null && Keyboard.current.f2Key.wasPressedThisFrame) { Debug.Log("[Game Manager] Data Saved"); SaveGame(); }
    }

    public void StartGame()
    {
        player.transform.position = new Vector3(467f, 7f, 462f);
    }

    public void SaveGame()
    {
        SaveData data = new SaveData();
        data.health = pm.playerClass.GetHealth();
        data.position = player.transform.position;
        data.artifacts = new bool[pm._artifacts.Length];
        data.ammo=PlayerShooting.instance._currentAmmo;
        data.availableAmmo=PlayerShooting.instance._availableAmmo;

        for (int i = 0; i < pm._artifacts.Length; i++)
        {
            data.artifacts[i] = pm._artifacts[i];
        }

        File.WriteAllText(SavePath, JsonUtility.ToJson(data));
    }

    public bool LoadGame()
    {
        if (!File.Exists(SavePath)) { return false; }

        SaveData data;

        try
        {
            data = JsonUtility.FromJson<SaveData>(File.ReadAllText(SavePath));
        }
        catch (System.ArgumentException)
        {
            return false;
        }

        player.transform.position = data.position;
        SetHealth(data.health);
        LoadArtifacts(data);
        PlayerShooting.instance._currentAmmo = (int)data.ammo;
        PlayerShooting.instance._availableAmmo = (int)data.availableAmmo;
        return true;
    }

    private void LoadArtifacts(SaveData data)
    {
        if (data.artifacts == null) { return; }

        JumpLogic jump = player.GetComponent<JumpLogic>();

        foreach (ArtifactPickup pickup in FindObjectsOfType<ArtifactPickup>())
        {
            int index = pickup.Index;

            if (index >= 0 && index < data.artifacts.Length && data.artifacts[index])
            {
                pickup.Collect(pm, jump);
            }
        }
    }

    private void SetHealth(float value)
    {
        float difference = value - pm.playerClass.GetHealth();

        if (difference < 0f) { pm.playerClass.Hurt(-difference); }
        else if (difference > 0f) { pm.playerClass.Healing(difference); }
    }
}