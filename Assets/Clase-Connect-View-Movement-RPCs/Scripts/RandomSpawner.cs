using System;
using System.Collections;
using System.Collections.Generic;
using Photon.Pun;
using Unity.VisualScripting;
using UnityEngine;
using Random = UnityEngine.Random;

public class RandomSpawner : MonoBehaviourPunCallbacks
{
    public GameObject objToSpawn;
    private int maxAmount = 10;
    
    private int currentAmount;
    
    private  PhotonView photonView;
    public PhotonView  PhotonView => photonView ?? GetComponent<PhotonView>();

    public override void OnJoinedRoom()
    {
        if (PhotonNetwork.IsMasterClient)
        {
            StartCoroutine(Spawn());
        }
    }

    private IEnumerator Spawn()
    {
        while (true)
        {
            yield return new WaitForSeconds(1f);
            //SpawnObj();
            Vector3 randomPos = new Vector3(Random.Range(-10,10),1,Random.Range(-10,10));
            PhotonView.RPC("RPC_SpawnObjForEveryone", RpcTarget.AllBuffered, randomPos);
            
            currentAmount++;

            if (currentAmount >= maxAmount)
            {
                yield break;
            }
        }
        
    }

    private void SpawnObj()
    {
        //Spawn for me
        // Vector3 randomPos = new Vector3(Random.Range(-10,10),1,Random.Range(-10,10));
        //
        // PhotonNetwork.Instantiate(objToSpawn.name, 
        // randomPos, 
        // Quaternion.identity, 0);
        //
        // print("Object Spawned " + objToSpawn.name);
        //
       
    }

    [PunRPC]
    public void RPC_SpawnObjForEveryone(Vector3 pos)
    {
        //Spawn for everyone
        Instantiate(objToSpawn, pos, Quaternion.identity);
        print("Object Spawned " + objToSpawn.name);
    }
}
