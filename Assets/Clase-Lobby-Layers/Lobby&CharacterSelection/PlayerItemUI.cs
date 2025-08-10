using System.Collections;
using System.Collections.Generic;
using Photon.Pun;
using Photon.Realtime;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerItemUI : MonoBehaviourPunCallbacks
{
    [SerializeField] private TMP_Text playerNickName;
    [SerializeField] private Image playerImage;
    [SerializeField] private Sprite[] avatars;

    private Player player;
    
    ExitGames.Client.Photon.Hashtable customProperties = 
        new ExitGames.Client.Photon.Hashtable();
    
    private const string PLAYER_AVATAR_PROP = "player_avatar";
    
    public void SetUp(Player player)
    {
        this.player = player;
        playerNickName.text = player.NickName;
        UpdatePlayerAvatar();
    }

    void Update()
    {
        if (this.player != PhotonNetwork.LocalPlayer)
            return;

        if (Input.GetKeyDown(KeyCode.Space))
        {
            ChangeToNextAvatar();
        }
    }

    private void ChangeToNextAvatar()
    {
        if ((int)customProperties[PLAYER_AVATAR_PROP] == avatars.Length - 1)
        {
            customProperties[PLAYER_AVATAR_PROP] = 0;
        }
        else
        {
            customProperties[PLAYER_AVATAR_PROP] = (int)customProperties[PLAYER_AVATAR_PROP] + 1;
        }
        
        PhotonNetwork.SetPlayerCustomProperties(customProperties);
    }

    public override void OnPlayerPropertiesUpdate(Player newPlayer, ExitGames.Client.Photon.Hashtable changedProperties)
    {
        if (newPlayer == this.player)
        {
            UpdatePlayerAvatar();
        }
    }

    private void UpdatePlayerAvatar()
    {
        if (player.CustomProperties.ContainsKey(PLAYER_AVATAR_PROP))
        {
            playerImage.sprite = avatars[(int)player.CustomProperties[PLAYER_AVATAR_PROP]];
            customProperties[PLAYER_AVATAR_PROP] = (int)player.CustomProperties[PLAYER_AVATAR_PROP];
        }
        else
        {
            customProperties[PLAYER_AVATAR_PROP] = 0;
        }
    }

}
