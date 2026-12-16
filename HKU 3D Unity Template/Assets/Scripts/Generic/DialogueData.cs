using UnityEngine;
using UnityEngine.Localization;

[CreateAssetMenu(menuName = "Dialogue/Dialogue Data")]
public class DialogueData : ScriptableObject
{
    public LocalizedString[] lines;
}
