using System;
using System.Collections;
using System.Collections.Generic;
using Photon.Realtime;
using UnityEngine;

public class ConnectionManager : Singleton<ConnectionManager>
{
    public PhotonPUNConnectionManager photonManager;
    
    private Action OnConnectedToServer;
    
    public Action OnJoinedRoom;
    
    //public Action<Player> OnPlayerEnteredRoom;
    //public Action<Player> OnPlayerLeftRoom;
    
    
    public Action OnPlayerEnteredRoom;
    public Action OnPlayerLeftRoom;
    
    private List<RoomInfo> rooms = new List<RoomInfo>();
    
    private void Start()
    {
        photonManager.Init(HandleJoinedRoom,
            HandleRoomCreated,
            HandleNewPlayerInRoom,
            HandlePlayerLeftRoom);
    }

    public void SetNickName(string nickname)
    {
        photonManager.SetNickname(nickname);
    }

    #region Connection
    public void ConnectToServer(Action connectionCallback = null)
    {
        photonManager.ConnectToServer(HandleConnectionToServer);
        OnConnectedToServer += connectionCallback;
    }

    private void HandleConnectionToServer()
    {
        OnConnectedToServer?.Invoke();
    }
    #endregion
    
    #region Scenes

    public void LoadSceneForEveryone(string sceneName)
    {
        photonManager.LoadSceneForAll(sceneName);
    }


    #endregion

    
    #region Rooms and Lobby

    //TODO> Improvement - Create a wrapper to avoid using Room Class
    public Room GetRoom()
    {
        return photonManager.GetCurrentRoom();
    }

    public string GetCurrentRoomName()
    {
        string name = photonManager.GetCurrentRoom().Name;
        return name;
    }

    public void JoinLobby()
    {
        photonManager.JoinLobby();
    }
    
    private void HandleJoinedRoom()
    {
        OnJoinedRoom?.Invoke();
    }

    public void JoinSelectedRoom(string roomName)
    {
        photonManager.JoinRoom(roomName);
    }

    public void CreateRoom(string roomName)
    {
        photonManager.CreateRoom(roomName);
    }

    private void HandleRoomCreated(List<RoomInfo> rooms)
    {
        this.rooms = rooms;
    }

    public List<RoomInfo> GetAllRooms()
    {
        return rooms;
    }


    #endregion
    
    #region Players

    public Dictionary<int, Player> GetPlayersInRoom()
    {
        return photonManager.GetPlayersInRoom();
    }


    public void HandleNewPlayerInRoom()
    {
        OnPlayerEnteredRoom?.Invoke();
    }

    public void HandlePlayerLeftRoom()
    {
        OnPlayerLeftRoom?.Invoke();
    }

    #endregion
    

}
