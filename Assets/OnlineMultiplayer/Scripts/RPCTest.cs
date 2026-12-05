using UnityEngine;
using Unity.Netcode;

public class RPCTest : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    [Rpc(SendTo.Server)]
    public void PingRpc(int pingCount)
    {
        // Server -> Clients because PongRpc sends to NotServer
        // Note: This will send to all clients.
        // Sending to the specific client that requested the pong will be discussed in the next section.
        PongRpc(pingCount, "PONG!");
    }

    [Rpc(SendTo.NotServer)]
    void PongRpc(int pingCount, string message)
    {
        Debug.Log($"Received pong from server for ping {pingCount} and message {message}");
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.P))
        {   
            Debug.Log("Attempting to press P");
            if (NetworkManager.Singleton.IsClient) 
            {
                // Client -> Server because PingRpc sends to Server
                Debug.Log("Attempting to send proper ping");
                PingRpc(0);
            }
            PingRpc(0);
        }
    }

    
}
