using UnityEngine;
using Unity.Netcode;

public class GameScoreManager : NetworkBehaviour
{
    public static GameScoreManager Instance { get; private set; }

    public NetworkVariable<int> Player1Score = new NetworkVariable<int>(0);
    public NetworkVariable<int> Player2Score = new NetworkVariable<int>(0);
    public NetworkVariable<int> WinningPlayer = new NetworkVariable<int>(0); //0=no winner 1=player1 2=player2

    [SerializeField] private Rigidbody player1;
    [SerializeField] private Rigidbody player2;
    [SerializeField] private Rigidbody ball;

    private bool isResetting;

    private void Awake()
    {
        Instance = this;
    }

    public void AddGoal(PlayerSide scoringSide)
    {
        if (!IsServer || isResetting)
            return;

        if (scoringSide == PlayerSide.Player1)
            Player1Score.Value++;
        else
            Player2Score.Value++;

        Debug.Log("Player 1: " + Player1Score.Value + " | Player 2: " + Player2Score.Value);

        if (Player1Score.Value >= 3 || Player2Score.Value >= 3)
        {
            WinningPlayer.Value = (int)scoringSide + 1;
            Invoke(nameof(ShutdownGame), 3f);
            return;
        }

        ResetAfterGoal();
    }

    private void ShutdownGame()
    {
        NetworkManager.Singleton.Shutdown();
    }

    private void ResetAfterGoal()
    {
        isResetting = true;

        // Reset Player 1
        player1.position = new Vector3(-6f, 1f, 0f);
        player1.rotation = Quaternion.identity;
        player1.linearVelocity = Vector3.zero;
        player1.angularVelocity = Vector3.zero;

        // Reset Player 2
        player2.position = new Vector3(6f, 1f, 0f);
        player2.rotation = Quaternion.identity;
        player2.linearVelocity = Vector3.zero;
        player2.angularVelocity = Vector3.zero;

        // Reset Ball
        ball.position = new Vector3(0f, 0.4f, 0f);
        ball.rotation = Quaternion.identity;
        ball.linearVelocity = Vector3.zero;
        ball.angularVelocity = Vector3.zero;

        player1.GetComponent<PlayerMovement>().SetMovementInput(Vector3.zero);
        player2.GetComponent<PlayerMovement>().SetMovementInput(Vector3.zero);

        isResetting = false;
    }
}