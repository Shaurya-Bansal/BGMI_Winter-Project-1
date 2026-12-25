using UnityEngine;
using Unity.Netcode;

public class GameNetworkManager : MonoBehaviour
{
    [Header("Player References")]
    [SerializeField] private NetworkObject player1;
    [SerializeField] private NetworkObject player2;

    private void Start()
    {
        NetworkManager.Singleton.OnClientConnectedCallback += OnClientConnected;
    }

    private void OnDestroy()
    {
        if (NetworkManager.Singleton != null)
        {
            NetworkManager.Singleton.OnClientConnectedCallback -= OnClientConnected;
        }
    }

    public void StartHost()
{
    Debug.Log("Host button clicked");
    bool success = NetworkManager.Singleton.StartHost();
    Debug.Log("Host started: " + success);
}

public void StartClient()
{
    Debug.Log("Client button clicked");
    bool success = NetworkManager.Singleton.StartClient();
    Debug.Log("Client started: " + success);
}

    private void OnClientConnected(ulong clientId)
    {
        if (NetworkManager.Singleton.IsServer)
        {
            if (clientId != NetworkManager.ServerClientId && player2.OwnerClientId == NetworkManager.ServerClientId)
            {
                player2.ChangeOwnership(clientId);
                Debug.Log("Player2 assigned to Client: " + clientId);
            }    
        }
    }
}
