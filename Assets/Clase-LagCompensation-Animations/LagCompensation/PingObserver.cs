using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;

public class PingObserver : MonoBehaviour
{
    void Start()
    {
        InvokeRepeating("CheckPing", 5f, 3f);   
    }

    private void CheckPing()
    {
        int ping = PhotonNetwork.GetPing();

        if (ping >= 200)
        {
            Debug.Log("Ping too high!");
        }
    }

}
