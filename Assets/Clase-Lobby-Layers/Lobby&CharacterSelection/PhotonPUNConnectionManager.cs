using System;
using System.Collections;
using System.Collections.Generic;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;

public class PhotonPUNConnectionManager : MonoBehaviourPunCallbacks
{

    public Action OnConnectedToServer;
    public Action OnJoinedRoomEvent;
    public Action<List<RoomInfo>> OnNewRoomCreated;
    
    public Action OnPlayerEnteredRoomEvent;
    public Action OnPlayerLeftRoomEvent;

    public void Init(Action onJoinRoom, Action<List<RoomInfo>> onRoomCreated,
        Action onPlayerEnterRomCallback, Action onPlayerLeftCallback)
    {
        OnJoinedRoomEvent += onJoinRoom;
        OnNewRoomCreated += onRoomCreated;
        
        OnPlayerEnteredRoomEvent += onPlayerEnterRomCallback;
        OnPlayerLeftRoomEvent += onPlayerLeftCallback;
    }

    public void SetNickname(string nickname)
    {
        PhotonNetwork.NickName = nickname;
    }

    public void ConnectToServer(Action onConnect = null)
    {
        PhotonNetwork.ConnectUsingSettings();
        OnConnectedToServer += onConnect;
    }

    public override void OnConnectedToMaster()
    {
        Debug.Log("OnConnectedToMaster");
        OnConnectedToServer?.Invoke();
    }


    public void JoinLobby()
    {
        PhotonNetwork.JoinLobby();
    }

    public void CreateRoom(string roomName)
    {
        //PhotonNetwork.CreateRoom(roomName);
        
        RoomOptions roomOptions = new RoomOptions();
        roomOptions.MaxPlayers = 4;
        roomOptions.IsVisible = true;
        roomOptions.IsOpen = true;
        roomOptions.EmptyRoomTtl = 100;
        roomOptions.PlayerTtl = 100000;
        roomOptions.BroadcastPropsChangeToAll = true;
        
        PhotonNetwork.CreateRoom(roomName, roomOptions);
        
        //DOC> https://doc-api.photonengine.com/en/pun/current/class_photon_1_1_realtime_1_1_enter_room_params.html
    }

    public void JoinRoom(string roomName)
    {
        PhotonNetwork.JoinRoom(roomName);
    }

    public override void OnJoinedRoom()
    {
        OnJoinedRoomEvent?.Invoke();
        Debug.Log("OnJoinedRoom");
    }

    public Room GetCurrentRoom()
    {
        return PhotonNetwork.CurrentRoom;
    }

    public void OnCreateRoomFailed(short returnCode, string message)
    {
        //Handle error here
    }

    public override void OnRoomListUpdate(List<RoomInfo> roomList)
    {
        //TODO: Improvement Add a check so we update the list every x amount of seconds
        
        print("Rooms amount> " + roomList.Count);
        
        OnNewRoomCreated?.Invoke(roomList);
        //PhotonNetwork.GetCustomRoomList()
        //DOC> https://doc-api.photonengine.com/en/pun/current/class_photon_1_1_pun_1_1_photon_network.html#a9e8c0a76b73deabc5c85d11e683eb09f
    }

    public void LeaveRoom()
    {
        PhotonNetwork.LeaveRoom();
    }

    public override void OnLeftRoom()
    {
        base.OnLeftRoom();
    }


    public Dictionary<int,Player> GetPlayersInRoom()
    {
        return PhotonNetwork.CurrentRoom.Players;
    }

    public override void OnPlayerEnteredRoom(Player newPlayer)
    {
        OnPlayerEnteredRoomEvent?.Invoke();   
    }

    public override void OnPlayerLeftRoom(Player otherPlayer)
    {
        OnPlayerLeftRoomEvent?.Invoke();
    }


    public void LoadSceneForAll(string sceneName)
    {
        PhotonNetwork.LoadLevel(sceneName);
    }
}
