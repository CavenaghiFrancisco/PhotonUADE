using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;
using TMPro;

public class SimplePlayer : MonoBehaviourPunCallbacks
{
    [SerializeField]private TextMeshProUGUI nicknameUI;
    [SerializeField]private float moveSpeed;
    [SerializeField]private LayerMask collisionMask;

    private  PhotonView photonView;
    public PhotonView  PhotonView => photonView ?? GetComponent<PhotonView>();

    void Start()
    {
        photonView = GetComponent<PhotonView>();
    }

    void Update()
    {
        if (PhotonView.IsMine)
        {
            float horizontal = Input.GetAxisRaw("Horizontal");
            float vertical = Input.GetAxisRaw("Vertical");
            
            Vector3  movement = new Vector3(horizontal,0.0f,vertical);
            
            transform.Translate(movement.normalized * moveSpeed * Time.deltaTime); 
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if(!PhotonView.IsMine)
            return;
        
        if ((collisionMask.value & (1 << collision.transform.gameObject.layer)) > 0)
        {
            PhotonView.RPC("RPC_InformCollision",
                RpcTarget.AllBuffered,
                PhotonNetwork.LocalPlayer.NickName);
        }
    }

    [PunRPC]
    public void RPC_InformCollision(string name)
    {
        Debug.Log(name + " Collision!");
    }

    [ContextMenu("GetID")]
    public void PrintID()
    {
        print(PhotonView.ViewID);
        print(PhotonNetwork.NickName);
    }

    
    [PunRPC]
    public void RPC_SetNickname(string name)
    {
        nicknameUI.text = name;
    }
}
