using UnityEngine;
using UnityEngine.UI;

public class ScoreboardUI : MonoBehaviour
{
    public Text player1ScoreText;
    public Text player2ScoreText;
    public Text winningPlayer;

    void Update()
    {
        player1ScoreText.text = GameScoreManager.Instance.Player1Score.Value.ToString();
        player2ScoreText.text = GameScoreManager.Instance.Player2Score.Value.ToString();

        int playerNo = GameScoreManager.Instance.WinningPlayer.Value;
        if (playerNo != 0) winningPlayer.text = "Player " + playerNo + " wins!";
    }
}