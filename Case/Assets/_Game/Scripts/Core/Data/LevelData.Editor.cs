#if UNITY_EDITOR
using System.Collections.Generic;
using _Game.Scripts.Core.Enums;
using Sirenix.OdinInspector;
using UnityEditor;
using UnityEngine;

namespace _Game.Scripts.Core.Data
{
    public partial class LevelData
    {
        private const int ColorCount = 6;

        private static readonly UnitColor[] ChartColors =
        {
            UnitColor.Blue,
            UnitColor.Red,
            UnitColor.Yellow,
            UnitColor.Purple,
            UnitColor.Green,
        };

        [System.NonSerialized] private bool  _firstCellCaptured;
        [System.NonSerialized] private float _firstCellX;
        [System.NonSerialized] private float _firstCellY;
        [System.NonSerialized] private float _strideX;
        [System.NonSerialized] private float _strideY;
        [System.NonSerialized] private bool  _keyHandledThisFrame;
        [System.NonSerialized] private EventType _lastEventType = EventType.Ignore;

        private UnitColor DrawCell(Rect rect, UnitColor value)
        {
            EditorGUI.DrawRect(rect, ColorFor(value));

            var e = Event.current;

            if (e.type != _lastEventType)
            {
                _firstCellCaptured = false;
                _lastEventType = e.type;
                if (e.type == EventType.Layout)
                    _keyHandledThisFrame = false;
            }

            if (!_firstCellCaptured)
            {
                _firstCellX        = rect.x;
                _firstCellY        = rect.y;
                _strideX           = 0f;
                _strideY           = 0f;
                _firstCellCaptured = true;
            }
            else
            {
                if (_strideX == 0f && Mathf.Abs(rect.x - _firstCellX) > 1f)
                    _strideX = Mathf.Abs(rect.x - _firstCellX);

                if (_strideY == 0f && Mathf.Abs(rect.y - _firstCellY) > 1f)
                    _strideY = Mathf.Abs(rect.y - _firstCellY);
            }

            var w = _layout.GetLength(0);
            var h = _layout.GetLength(1);

            float sX = _strideX > 0f ? _strideX : Mathf.Max(rect.width, 1f);
            float sY = _strideY > 0f ? _strideY : Mathf.Max(rect.height, 1f);

            var cellX = Mathf.Clamp(Mathf.RoundToInt((rect.x - _firstCellX) / sX), 0, w - 1);
            var cellY = Mathf.Clamp(Mathf.RoundToInt((rect.y - _firstCellY) / sY), 0, h - 1);
            var cellKey = new Vector2Int(cellX, cellY);
            
            var isHidden = _hiddenCells != null && _hiddenCells.Contains(cellKey);

            var style = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontStyle = FontStyle.Bold,
            };
            style.normal.textColor = value == UnitColor.None
                ? new Color(0.55f, 0.55f, 0.55f)
                : Color.white;

            GUI.Label(rect, ((int)value).ToString(), style);

            if (isHidden)
            {
                var badgeSize = Mathf.Min(rect.width, rect.height) * 0.4f;
                var badgeRect = new Rect(rect.xMax - badgeSize - 2f, rect.y + 2f, badgeSize, badgeSize);
                EditorGUI.DrawRect(badgeRect, new Color(0f, 0f, 0f, 0.65f));

                var hStyle = new GUIStyle(GUI.skin.label)
                {
                    alignment = TextAnchor.MiddleCenter,
                    fontStyle = FontStyle.Bold,
                };
                hStyle.normal.textColor = Color.white;
                GUI.Label(badgeRect, "H", hStyle);
            }

            if (!_keyHandledThisFrame
                && e.type == EventType.KeyDown
                && rect.Contains(e.mousePosition))
            {
                if (e.keyCode == KeyCode.H)
                {
                    if (value != UnitColor.None)
                    {
                        _hiddenCells ??= new HashSet<Vector2Int>();
                        if (!_hiddenCells.Add(cellKey)) _hiddenCells.Remove(cellKey);

                        GUI.changed = true;
                        EditorUtility.SetDirty(this);
                        _keyHandledThisFrame = true;
                        e.Use();
                    }
                }
                else
                {
                    var num = KeyToNumber(e.keyCode);
                    if (num.HasValue && num.Value < ColorCount)
                    {
                        value = (UnitColor)num.Value;
                        GUI.changed = true;
                        _keyHandledThisFrame = true;
                        e.Use();
                    }
                }
            }

            return value;
        }

        private static readonly Color OkTint   = new(0.30f, 0.85f, 0.40f);
        private static readonly Color FailTint = new(0.95f, 0.45f, 0.35f);
        private static readonly Color IdleTint = new(0.55f, 0.55f, 0.55f);

        [OnInspectorGUI, PropertyOrder(100)]
        private void DrawColorCountChart()
        {
            var counts = CountColors();

            EditorGUILayout.Space(8);
            EditorGUILayout.LabelField("Color Distribution (must be a multiple of 3)", EditorStyles.boldLabel);

            var rect = GUILayoutUtility.GetRect(0, 26, GUILayout.ExpandWidth(true));
            DrawChips(rect, counts);
        }

        private int[] CountColors()
        {
            var counts = new int[ColorCount];
            var w = _layout.GetLength(0);
            var h = _layout.GetLength(1);

            for (var x = 0; x < w; x++)
                for (var y = 0; y < h; y++)
                    counts[(int)_layout[x, y]]++;

            return counts;
        }

        private static void DrawChips(Rect rect, int[] counts)
        {
            var slotW      = rect.width / ChartColors.Length;
            var swatchSize = rect.height - 4f;

            var labelStyle = new GUIStyle(EditorStyles.boldLabel)
            {
                alignment = TextAnchor.MiddleLeft,
            };

            for (var i = 0; i < ChartColors.Length; i++)
            {
                var color = ChartColors[i];
                var count = counts[(int)color];
                var slotX = rect.x + i * slotW;

                var swatchRect = new Rect(slotX + 4f, rect.y + 2f, swatchSize, swatchSize);
                EditorGUI.DrawRect(swatchRect, ColorFor(color));

                var (text, tint) = StatusFor(count);
                var prev = labelStyle.normal.textColor;
                labelStyle.normal.textColor = tint;
                var labelRect = new Rect(swatchRect.xMax + 6f, rect.y, slotW - swatchSize - 14f, rect.height);
                GUI.Label(labelRect, $"{count}  {text}", labelStyle);
                labelStyle.normal.textColor = prev;
            }
        }

        private static (string label, Color tint) StatusFor(int count)
        {
            if (count == 0)     return ("—",  IdleTint);
            if (count % 3 == 0) return ("✓",  OkTint);
            return ($"need +{3 - (count % 3)}", FailTint);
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
            UnitColor.Green  => new Color(0.25f, 0.85f, 0.25f),
            _                => Color.gray,
        };
    }
}
#endif
