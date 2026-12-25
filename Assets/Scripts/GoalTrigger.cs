using UnityEngine;
using Unity.Netcode;

public class GoalTrigger : NetworkBehaviour
{
    [Header("Scoring")]
    [SerializeField] private PlayerSide scoringSide;

    private void OnTriggerEnter(Collider other)
    {
        if (!IsServer || !IsSpawned)
            return;

        if (!other.CompareTag("Ball"))
            return;

        GameScoreManager.Instance.AddGoal(scoringSide);
    }
}
