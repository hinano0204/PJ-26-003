
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using UnityEngine;
using UnityEngine.UI;
using System.Net;
using System.Net.Sockets;

public class Director : MonoBehaviour
{
    public GameObject toggle;
    public GameObject inputField;
    public GameObject lobbyManagerPrefab;

    void Start()
    {
        string ipAddress = "";

        // 自分のIPv4アドレスを取得
        var host = Dns.GetHostEntry(Dns.GetHostName());

        foreach (var ip in host.AddressList)
        {
            if (ip.AddressFamily == AddressFamily.InterNetwork)
            {
                ipAddress = ip.ToString();
                break;
            }
        }

        inputField.GetComponent<InputField>().text = ipAddress;
    }

    // ログインボタンがクリックされたとき
    public void OnClick()
    {
        string ipAddress = inputField.GetComponent<InputField>().text;

        var networkManager = NetworkManager.Singleton;

        // 既に起動している場合は処理しない
        if (networkManager.IsListening)
        {
            Debug.LogWarning("既にネットワークが起動しています。");
            return;
        }

        // IPアドレスを設定
        var transport = networkManager.GetComponent<UnityTransport>();

        transport.SetConnectionData(ipAddress, 7777);

        bool isHost = toggle.GetComponent<Toggle>().isOn;

        if (isHost)
        {
            // ホストとして起動
            if (networkManager.StartHost())
            {
                Debug.Log("ホスト起動成功");

                // LobbyManagerを生成
                var lobbyManagerObject = Instantiate(lobbyManagerPrefab);

                lobbyManagerObject.GetComponent<NetworkObject>().Spawn();
            }
            else
            {
                Debug.LogError("ホスト起動失敗");
                return;
            }
        }
        else
        {
            // クライアントとして起動
            if (networkManager.StartClient())
            {
                Debug.Log("クライアント接続開始");
            }
            else
            {
                Debug.LogError("クライアント起動失敗");
                return;
            }
        }

        // ロビー画面を表示
        LobbyUI.Instance.ShowLobby();
    }
}
