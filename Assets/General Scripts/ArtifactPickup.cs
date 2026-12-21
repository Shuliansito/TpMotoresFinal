using UnityEngine;

public class ArtifactPickup : MonoBehaviour
{
    public const int Total = 3;
    public static int Collected;

    [SerializeField] private float _speedBonus = 1f;
    [SerializeField] private float _jumpBonus = 0.5f;
    [SerializeField] private float _lungsBonus = 0.2f;

    private bool _picked;

    public int Index
    {
        get
        {
            string artifactName = gameObject.name;

            if (artifactName.StartsWith("Velocidad")) { return 0; }
            if (artifactName.StartsWith("Salto")) { return 1; }
            if (artifactName.StartsWith("Pulmones")) { return 2; }

            return -1;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        PlayerMovement player = other.GetComponentInParent<PlayerMovement>();

        if (player == null) { return; }

        Collect(player, other.GetComponentInParent<JumpLogic>());
    }

    public void Collect(PlayerMovement player, JumpLogic jump)
    {
        if (_picked) { return; }

        _picked = true;
        ApplyPower(player, jump);
        Collected++;
        Destroy(gameObject);
    }

    private void ApplyPower(PlayerMovement player, JumpLogic jump)
    {
        switch (Index)
        {
            case 0:
                player.AddSpeed(_speedBonus);
                break;
            case 1:
                jump.AddJump(_jumpBonus);
                break;
            case 2:
                player.ReduceStaminaDrain(_lungsBonus);
                break;
            default:
                return;
        }

        player._artifacts[Index] = true;
    }
}