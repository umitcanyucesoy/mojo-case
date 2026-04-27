using Sirenix.OdinInspector;
using UnityEngine;

namespace _Game.Scripts.Core.Data
{
    [CreateAssetMenu(menuName = "Game/Save Data", fileName = "SaveData")]
    public class SaveData : ScriptableObject
    {
        [Title("Save Keys")]
        [ShowInInspector, DisplayAsString]
        public const string CurrentLevel = "current_level";

        [Button(ButtonSizes.Large), GUIColor(0.95f, 0.45f, 0.35f), PropertySpace(SpaceBefore = 12)]
        private void ResetSave()
        {
#if UNITY_EDITOR
            var confirmed = UnityEditor.EditorUtility.DisplayDialog(
                "Reset Save",
                "All save keys will be deleted. Are you sure?",
                "Yes",
                "No");

            if (!confirmed) return;
#endif
            PlayerPrefs.DeleteAll();
            PlayerPrefs.Save();
            Debug.Log("[SaveData] All save keys cleared.");
        }
    }
}
