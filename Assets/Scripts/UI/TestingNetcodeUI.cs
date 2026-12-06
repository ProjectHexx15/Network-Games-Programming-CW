using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using UnityEngine.UI;
using Unity.Netcode;

public class TestingNetcodeUI : MonoBehaviour
{
    [SerializeField] private Button startHostButton;
    [SerializeField] private Button startClientButton;

    private void Awake()
    {
        startHostButton.onClick.AddListener(() => {
            NetworkManager.Singleton.StartHost();
            Debug.Log("Host started");
            Hide();
        });    

        startClientButton.onClick.AddListener(() => {
             NetworkManager.Singleton.StartClient();
             Debug.Log("Client started");
             Hide();
         });

    }

    private void Hide()
    {
        gameObject.SetActive(false);     
    }
}
