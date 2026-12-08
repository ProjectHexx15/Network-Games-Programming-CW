using UnityEngine;
using Unity.Services.Core;
using Unity.Services.Authentication;
using Unity.Services.Relay;
using Unity.Services.Relay.Models;

using Unity.Netcode;
using Unity.Netcode.Transports.UTP;

using Unity.Networking.Transport.Relay;

using System.Threading.Tasks;

// Handles unity authentication and relay networking, allowing hosting and joinig through join codes.

public class RelayManager : MonoBehaviour
{
    public static RelayManager Instance;

    public bool IsReady { get; private set; }

    public string CurrentJoinCode { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private async void Start()
    {
        await InitializeServices();
    }

    private async Task InitializeServices()
    {
        await UnityServices.InitializeAsync();

        if (!AuthenticationService.Instance.IsSignedIn)
        {
            await AuthenticationService.Instance.SignInAnonymouslyAsync();
        }

        IsReady = true;
    }

    public async Task<string> StartRelayHost(int maxPlayers)
    {
        Allocation allocation = await RelayService.Instance.CreateAllocationAsync(maxPlayers);

        string joinCode = await RelayService.Instance.GetJoinCodeAsync(allocation.AllocationId);

        UnityTransport transport = NetworkManager.Singleton.GetComponent<UnityTransport>();

        RelayServerData relayServerData = AllocationUtils.ToRelayServerData(allocation,"dtls");

        transport.SetRelayServerData(relayServerData);

        NetworkManager.Singleton.StartHost();

        CurrentJoinCode = joinCode;

        return joinCode;
    }

    public async Task<bool> StartRelayClient(string joinCode)
    {
        JoinAllocation allocation = await RelayService.Instance.JoinAllocationAsync(joinCode);

        UnityTransport transport = NetworkManager.Singleton.GetComponent<UnityTransport>();

        RelayServerData relayServerData = AllocationUtils.ToRelayServerData(allocation,"dtls");

        transport.SetRelayServerData(relayServerData);

        NetworkManager.Singleton.StartClient();

        return true;
    }

}
