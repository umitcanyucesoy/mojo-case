using _Game.Scripts.Core.Enums;
using Sirenix.OdinInspector;
using Sirenix.Serialization;
using UnityEngine;

namespace _Game.Scripts.Core.Data
{
    [CreateAssetMenu(menuName = "Game/Level Data", fileName = "LevelData")]
    public class LevelData : SerializedScriptableObject
    {
        [SerializeField, OnValueChanged(nameof(ResizeLayout))]
        private int width = 5;
        [SerializeField, OnValueChanged(nameof(ResizeLayout))]
        private int height = 5;

        [OdinSerialize]
        [TableMatrix(SquareCells = true, DrawElementMethod = nameof(DrawCell), HorizontalTitle = "X", VerticalTitle = "Y")]
        private UnitColor[,] _layout = new UnitColor[5, 5];

        public int Width  => width;
        public int Height => height;

        public UnitColor GetColor(int x, int y)
        {
            var flippedY = height - 1 - y;
            return _layout[x, flippedY];
        }

        private void ResizeLayout()
        {
            if (_layout != null
                && _layout.GetLength(0) == width
                && _layout.GetLength(1) == height) return;

            var newLayout = new UnitColor[width, height];

            if (_layout != null)
            {
                var copyW = Mathf.Min(width,  _layout.GetLength(0));
                var copyH = Mathf.Min(height, _layout.GetLength(1));

                for (var x = 0; x < copyW; x++)
                    for (var y = 0; y < copyH; y++)
                        newLayout[x, y] = _layout[x, y];
            }

            _layout = newLayout;
        }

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

            var e = UnityEngine.Event.current;
            if (e.type == EventType.KeyDown && rect.Contains(e.mousePosition))
            {
                var num = KeyToNumber(e.keyCode);
                if (num.HasValue && num.Value < 6)
                {
                    value = (UnitColor)num.Value;
                    GUI.changed = true;
                    e.Use();
                }
            }

            return value;
        }

        private static int? KeyToNumber(KeyCode k) => k switch
        {
            KeyCode.Alpha0 or KeyCode.Keypad0 => 0,
            KeyCode.Alpha1 or KeyCode.Keypad1 => 1,
            KeyCode.Alpha2 or KeyCode.Keypad2 => 2,
            KeyCode.Alpha3 or KeyCode.Keypad3 => 3,
            KeyCode.Alpha4 or KeyCode.Keypad4 => 4,
            KeyCode.Alpha5 or KeyCode.Keypad5 => 5,
            _                                 => null,
        };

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
