//using System.Collections.Generic;
//using Unity.Netcode;
//using UnityEngine;
//using UnityEngine.SceneManagement;

//// ロビー中の参加者リストをサーバー権威で管理し、スタート時にプレイヤーを生成するネットワークオブジェクト
//public class LobbyManager : NetworkBehaviour
//{
//    public static LobbyManager Instance { get; private set; }

//    public NetworkList<ulong> ConnectedClientIds = new NetworkList<ulong>();

//    [SerializeField] private GameObject playerPrefab;

//    private void Awake()
//    {
//        Instance = this;
//    }

//    public override void OnNetworkSpawn()
//    {
//        if (IsServer)
//        {
//            foreach (var clientId in NetworkManager.Singleton.ConnectedClientsIds)
//            {
//                ConnectedClientIds.Add(clientId);
//            }

//            NetworkManager.Singleton.OnClientConnectedCallback += HandleClientConnected;
//            NetworkManager.Singleton.OnClientDisconnectCallback += HandleClientDisconnected;
//        }
//    }

//    public override void OnNetworkDespawn()
//    {
//        if (IsServer && NetworkManager.Singleton != null)
//        {
//            NetworkManager.Singleton.OnClientConnectedCallback -= HandleClientConnected;
//            NetworkManager.Singleton.OnClientDisconnectCallback -= HandleClientDisconnected;
//        }

//        if (Instance == this)
//        {
//            Instance = null;
//        }
//    }

//    private void HandleClientConnected(ulong clientId)
//    {
//        if (!ConnectedClientIds.Contains(clientId))
//        {
//            ConnectedClientIds.Add(clientId);
//        }
//    }

//    private void HandleClientDisconnected(ulong clientId)
//    {
//        int index = ConnectedClientIds.IndexOf(clientId);
//        if (index >= 0)
//        {
//            ConnectedClientIds.RemoveAt(index);
//        }
//    }

//    // マスター（ホスト）がスタートボタンを押したときに呼び出す
//    public void StartGame()
//    {
//        if (!IsServer)
//        {
//            return;
//        }

//        NetworkManager.Singleton.SceneManager.OnLoadEventCompleted += HandleGameSceneLoaded;
//        NetworkManager.Singleton.SceneManager.LoadScene("main", LoadSceneMode.Single);
//    }

//    // Gameシーンへの遷移が全クライアントで完了してからプレイヤーを生成する
//    private void HandleGameSceneLoaded(string sceneName, LoadSceneMode mode, List<ulong> clientsCompleted, List<ulong> clientsTimedOut)
//    {
//        NetworkManager.Singleton.SceneManager.OnLoadEventCompleted -= HandleGameSceneLoaded;

//        foreach (var clientId in NetworkManager.Singleton.ConnectedClientsIds)
//        {
//            var playerObject = Instantiate(playerPrefab);
//            playerObject.GetComponent<NetworkObject>().SpawnAsPlayerObject(clientId);
//        }
//    }
//}


using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;

// ロビー中の参加者リストを管理し、ゲーム開始時にプレイヤーを生成する
public class LobbyManager : NetworkBehaviour
{
    public static LobbyManager Instance { get; private set; }

    public NetworkList<ulong> ConnectedClientIds = new NetworkList<ulong>();

    [SerializeField] private GameObject playerPrefab;

    private void Awake()
    {
        Instance = this;
    }

    public override void OnNetworkSpawn()
    {
        if (IsServer)
        {
            foreach (var clientId in NetworkManager.Singleton.ConnectedClientsIds)
            {
                ConnectedClientIds.Add(clientId);
            }

            NetworkManager.Singleton.OnClientConnectedCallback += HandleClientConnected;
            NetworkManager.Singleton.OnClientDisconnectCallback += HandleClientDisconnected;
        }
    }

    public override void OnNetworkDespawn()
    {
        if (IsServer && NetworkManager.Singleton != null)
        {
            NetworkManager.Singleton.OnClientConnectedCallback -= HandleClientConnected;
            NetworkManager.Singleton.OnClientDisconnectCallback -= HandleClientDisconnected;
        }

        if (Instance == this)
        {
            Instance = null;
        }
    }

    private void HandleClientConnected(ulong clientId)
    {
        if (!ConnectedClientIds.Contains(clientId))
        {
            ConnectedClientIds.Add(clientId);
        }
    }

    private void HandleClientDisconnected(ulong clientId)
    {
        int index = ConnectedClientIds.IndexOf(clientId);

        if (index >= 0)
        {
            ConnectedClientIds.RemoveAt(index);
        }
    }

    // ホストがゲームを開始するときに呼び出す
    public void StartGame(string sceneName)
    {
        if (!IsServer)
        {
            return;
        }

        // シーン読み込み完了後の処理を登録
        NetworkManager.Singleton.SceneManager.OnLoadEventCompleted += HandleGameSceneLoaded;

        // 選択されたゲームシーンへ全員で移動
        NetworkManager.Singleton.SceneManager.LoadScene(
            sceneName,
            LoadSceneMode.Single
        );
    }

    // 全クライアントのシーン読み込み完了後にプレイヤーを生成
    private void HandleGameSceneLoaded(
        string sceneName,
        LoadSceneMode mode,
        List<ulong> clientsCompleted,
        List<ulong> clientsTimedOut)
    {
        NetworkManager.Singleton.SceneManager.OnLoadEventCompleted -= HandleGameSceneLoaded;

        // 読み込みに成功したクライアントにプレイヤーを生成
        foreach (var clientId in clientsCompleted)
        {
            var playerObject = Instantiate(playerPrefab);

            playerObject.GetComponent<NetworkObject>().SpawnAsPlayerObject(clientId);
        }
    }
}
