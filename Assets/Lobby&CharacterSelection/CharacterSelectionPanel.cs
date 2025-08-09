using System.Collections;
using System.Collections.Generic;
using Photon.Realtime;
using UnityEngine;

public class CharacterSelectionPanel : MonoBehaviour
{
   [SerializeField] private PlayerItemUI playerPrefab;
   [SerializeField] private Transform contentTransform;
   
   private List<PlayerItemUI> playersUI = new List<PlayerItemUI>();
   
   void Start()
   {
      ConnectionManager.instance.OnJoinedRoom += UpdatePlayers;
      ConnectionManager.instance.OnPlayerLeftRoom += UpdatePlayers;
      ConnectionManager.instance.OnPlayerEnteredRoom += UpdatePlayers;
      
      UpdatePlayers();
   }

   private void UpdatePlayers()
   {
      ClearPlayers();
      
      Dictionary<int, Player> players = ConnectionManager.instance.GetPlayersInRoom();
      print("Players count: " + players.Count);
      
      foreach (KeyValuePair<int,Player> player in players)
      {
         PlayerItemUI playerUI = Instantiate(playerPrefab, contentTransform);
         playerUI.SetUp(player.Value);
         playersUI.Add(playerUI);
         
      }
      
      
   }

   private void ClearPlayers()
   {
      foreach (PlayerItemUI playerItemUI in playersUI)
      {
         Destroy(playerItemUI.gameObject);
      }
      playersUI.Clear();
   }
}
