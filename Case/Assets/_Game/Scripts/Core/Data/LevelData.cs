using System;
using _Game.Scripts.Core.Enums;
using Sirenix.OdinInspector;
using Sirenix.Serialization;
using UnityEngine;

namespace _Game.Scripts.Core.Data
{
    [CreateAssetMenu(menuName = "Game/Level Data", fileName = "LevelData")]
    public class LevelData : SerializedScriptableObject
    {
        [OdinSerialize]
        [TableMatrix(SquareCells = true, DrawElementMethod = nameof(DrawCell), HorizontalTitle = "X →", VerticalTitle = "↓ Y")]
        private UnitColor[,] _layout = new UnitColor[5, 5];

        public int Width  => _layout?.GetLength(0) ?? 0;
        public int Height => _layout?.GetLength(1) ?? 0;

        public UnitColor GetColor(int x, int y) => _layout[x, y];

#if UNITY_EDITOR
        private static UnitColor DrawCell(Rect rect, UnitColor value)
        {
            UnityEditor.EditorGUI.DrawRect(rect, ColorFor(value));

            var style = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontStyle = FontStyle.Bold,
            };
            style.normal.textColor = value == UnitColor.None
                ? new Color(0.55f, 0.55f, 0.55f)
                : Color.white;

            GUI.Label(rect, ((int)value).ToString(), style);

            if (Event.current.type == EventType.MouseDown && rect.Contains(Event.current.mousePosition))
            {
                var values = (UnitColor[])Enum.GetValues(typeof(UnitColor));
                var idx    = Array.IndexOf(values, value);
                value = values[(idx + 1) % values.Length];

                GUI.changed = true;
                Event.current.Use();
            }

            return value;
        }

        private static Color ColorFor(UnitColor c) => c switch
        {
            UnitColor.None   => new Color(0.18f, 0.18f, 0.18f),
            UnitColor.Blue   => new Color(0.20f, 0.40f, 0.95f),
            UnitColor.Red    => new Color(0.95f, 0.25f, 0.25f),
            UnitColor.Yellow => new Color(0.95f, 0.85f, 0.15f),
            UnitColor.Purple => new Color(0.65f, 0.25f, 0.85f),
            UnitColor.Orange => new Color(0.95f, 0.55f, 0.10f),
            _                => Color.gray,
        };
#endif
    }
}
