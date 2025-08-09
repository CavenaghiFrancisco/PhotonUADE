using System.Collections;
using System.Collections.Generic;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;

public class GameStarter : MonoBehaviourPunCallbacks
{
    [SerializeField] private PhotonView playerPrefab;
    [SerializeField] private Transform playerSpawn;
    
    [SerializeField] private List<Transform> playerSpawnPositions = new List<Transform>();
    
    private int currentSpawnIndex = -1;
    
    void Start()
    {
        PhotonNetwork.JoinRandomOrCreateRoom();
    }

    public override void OnJoinedRoom()
    {
        // GameObject player = PhotonNetwork.Instantiate(playerPrefab.name, 
        //     GetPlayerSpawnPosition().position, 
        //     playerSpawn.rotation, 0);


        StartCoroutine(WaitForSpawnPoint());
        
    }

    private IEnumerator WaitForSpawnPoint()
    {
        if(!PhotonNetwork.IsMasterClient)
        {
            yield return new WaitUntil(() => currentSpawnIndex > -1 );
        }
        else
        {
            currentSpawnIndex = 0;
        }

        GameObject player = PhotonNetwork.Instantiate(playerPrefab.name, 
            GetPlayerSpawnPosition().position, 
            playerSpawn.rotation, 0);
        
        player.GetComponent<PhotonView>().RPC("RPC_SetNickname",
            RpcTarget.AllBuffered,
            PlayerPrefs.GetString("playerNickname"));

        currentSpawnIndex++;
        this.GetComponent<PhotonView>().RPC("RPC_UpdateSpawnIndex",
            RpcTarget.AllBuffered,
            currentSpawnIndex);
    }

    private Transform GetPlayerSpawnPosition()
    {
        if (currentSpawnIndex < playerSpawnPositions.Count)
        {
            return playerSpawnPositions[currentSpawnIndex];
        }
        else
        {
            return playerSpawnPositions[currentSpawnIndex % playerSpawnPositions.Count];
        }
    }


    public override void OnPlayerEnteredRoom(Player newPlayer)
    {   
        print("Player " + newPlayer.NickName + " entered the room");
    }

    [PunRPC]
    public void RPC_UpdateSpawnIndex(int  newIndex)
    {
        currentSpawnIndex = newIndex;
    }


}
