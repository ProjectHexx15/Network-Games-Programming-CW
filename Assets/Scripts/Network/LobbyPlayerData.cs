using Unity.Netcode;
using System;

public struct LobbyPlayerData : INetworkSerializable, IEquatable<LobbyPlayerData>
{
    public ulong ClientId;
    public bool Ready;

    public LobbyPlayerData(ulong clientId, bool ready)
    {
        ClientId = clientId;
        Ready = ready;
    }

    public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
    {
        serializer.SerializeValue(ref ClientId);
        serializer.SerializeValue(ref Ready);
    }

    public bool Equals(LobbyPlayerData other)
    {
        return ClientId == other.ClientId & Ready == other.Ready;
    }

    public override bool Equals(object obj)
    {
        return obj is LobbyPlayerData other && Equals(other);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(ClientId, Ready);
    }

}

