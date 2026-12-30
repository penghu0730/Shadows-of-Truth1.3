using UnityEngine;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class DialogueLine
{
    public string speakerName;       // 角色名稱（如：羅蘭、安吉拉）
    public Sprite characterSprite;   // 角色立繪（含不同表情）
    public bool isLeftSpeaker;       // true = 左邊說話，false = 右邊說話
    [TextArea(3, 5)]
    public string content;           // 台詞內容
}

[CreateAssetMenu(fileName = "NewConversation", menuName = "Dialogue/Conversation")]
public class DialogueData : ScriptableObject
{
    public string nextSceneName;     // 這段對話結束後要跳轉的場景名稱
    public List<DialogueLine> lines;
}