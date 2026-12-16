//using Unity.Netcode;
//using System.Collections;
//using System.Text;
//using UnityEngine;
//using UnityEngine.UI;

//// ロビー画面のUI制御（参加者リスト表示・マスターのみスタートボタン表示）
//public class LobbyUI : MonoBehaviour
//{
//    public static LobbyUI Instance { get; private set; }

//    [SerializeField] private GameObject loginToggle;
//    [SerializeField] private GameObject loginInputField;
//    [SerializeField] private GameObject loginButton;
//    [SerializeField] private GameObject lobbyPanel;
//    [SerializeField] private Text participantsText;
//    [SerializeField] private GameObject startButton;

//    private LobbyManager m_LobbyManager;

//    private void Awake()
//    {
//        Instance = this;
//        lobbyPanel.SetActive(false);
//    }

//    // ログイン（ホスト起動/クライアント接続）後にDirectorから呼び出される
//    public void ShowLobby()
//    {
//        loginToggle.SetActive(false);
//        loginInputField.SetActive(false);
//        loginButton.SetActive(false);

//        lobbyPanel.SetActive(true);
//        // スタートボタンはマスター（ホスト）にのみ表示
//        startButton.SetActive(NetworkManager.Singleton.IsHost);

//        StartCoroutine(WaitForLobbyManager());
//    }

//    private IEnumerator WaitForLobbyManager()
//    {
//        while (LobbyManager.Instance == null)
//        {
//            yield return null;
//        }

//        m_LobbyManager = LobbyManager.Instance;
//        m_LobbyManager.ConnectedClientIds.OnListChanged += _ => RefreshParticipantsList();
//        RefreshParticipantsList();
//    }

//    private void RefreshParticipantsList()
//    {
//        var builder = new StringBuilder();
//        foreach (var clientId in m_LobbyManager.ConnectedClientIds)
//        {
//            builder.Append("Player ").Append(clientId);
//            if (clientId == NetworkManager.ServerClientId)
//            {
//                builder.Append(" (マスター)");
//            }
//            builder.Append('\n');
//        }

//        participantsText.text = builder.ToString();
//    }

//    // スタートボタンのOnClickから呼び出される
//    public void OnStartClicked()
//    {
//        if (NetworkManager.Singleton.IsHost)
//        {
//            LobbyManager.Instance.StartGame();
//        }
//    }
//}


using Unity.Netcode;
using System.Collections;
using System.Text;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

// ロビー画面のUI制御
public class LobbyUI : MonoBehaviour
{
    public static LobbyUI Instance { get; private set; }

    [Header("ログイン画面")]
    [SerializeField] private GameObject loginToggle;
    [SerializeField] private GameObject loginInputField;
    [SerializeField] private GameObject loginButton;

    [Header("ロビー画面")]
    [SerializeField] private GameObject lobbyPanel;
    [SerializeField] private Text participantsText;
    [SerializeField] private GameObject startButton;

    [Header("ゲームシーン選択")]
   
    [SerializeField] private TMP_Dropdown gameSceneDropdown;

    [SerializeField] private Text selectedGameText;

    // 選択できるゲームシーン名
    private string[] gameScenes =
    {
        "main",
        "next",
        "main3D"
    };

    private LobbyManager m_LobbyManager;

    private void Awake()
    {
        Instance = this;

        lobbyPanel.SetActive(false);
    }

    // ログイン後にDirectorから呼び出される
    public void ShowLobby()
    {
        loginToggle.SetActive(false);
        loginInputField.SetActive(false);
        loginButton.SetActive(false);

        lobbyPanel.SetActive(true);

        bool isHost = NetworkManager.Singleton.IsHost;

        // ホストだけスタートボタンを表示
        startButton.SetActive(isHost);

        // ホストだけゲーム選択可能
        gameSceneDropdown.gameObject.SetActive(isHost);

        // クライアントは選択されたゲーム名を見る
        selectedGameText.gameObject.SetActive(!isHost);

        // Dropdownの選択肢を設定
        gameSceneDropdown.ClearOptions();

        gameSceneDropdown.AddOptions(
            new System.Collections.Generic.List<string>(gameScenes)
        );

        selectedGameText.text = gameScenes[0];

        // LobbyManagerを取得
        StartCoroutine(WaitForLobbyManager());
    }

    // LobbyManagerが生成されるまで待つ
    private IEnumerator WaitForLobbyManager()
    {
        while (LobbyManager.Instance == null)
        {
            yield return null;
        }

        m_LobbyManager = LobbyManager.Instance;

        m_LobbyManager.ConnectedClientIds.OnListChanged +=
            _ => RefreshParticipantsList();

        RefreshParticipantsList();
    }

    // 参加者リスト更新
    private void RefreshParticipantsList()
    {
        var builder = new StringBuilder();

        foreach (var clientId in m_LobbyManager.ConnectedClientIds)
        {
            builder.Append("Player ").Append(clientId);

            if (clientId == NetworkManager.ServerClientId)
            {
                builder.Append(" (マスター)");
            }

            builder.Append('\n');
        }

        participantsText.text = builder.ToString();
    }

    // ホストがゲームを開始
    
    public void OnStartClicked()
    {
        if (!NetworkManager.Singleton.IsHost)
            return;

        string selectedScene = gameScenes[gameSceneDropdown.value];

        LobbyManager.Instance.StartGame(selectedScene);
    }
}