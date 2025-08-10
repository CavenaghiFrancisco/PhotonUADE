using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class LobbyManager : MonoBehaviour
{

   [Space]
   [SerializeField] private TMP_InputField roomInputField;
   [SerializeField] private GameObject characterSelectionPanel;
   [SerializeField] private GameObject roomSelectionPanel;
   [SerializeField] private TMP_Text roomNameText;
   [SerializeField] private Button createRoomButton;

   void Start()
   {
      roomInputField.onValueChanged.AddListener(CheckRoomName);
      createRoomButton.onClick.AddListener(HandleCreateRoomClicked);

      ConnectionManager.instance.JoinLobby();
      ConnectionManager.instance.OnJoinedRoom += HandleJoinedRoom;
   }

   private void CheckRoomName(string roomName)
   {
      createRoomButton.interactable = roomName.Length > 0;
   }

   private void HandleCreateRoomClicked()
   {
      ConnectionManager.instance.CreateRoom(roomInputField.text);
   }
   
   private void HandleJoinedRoom()
   {
      roomSelectionPanel.SetActive(false);
      characterSelectionPanel.SetActive(true);
      
      roomNameText.text = ConnectionManager.instance.GetCurrentRoomName();
   }
}
