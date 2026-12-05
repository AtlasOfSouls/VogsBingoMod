/// author: AtlasOfSouls
/// © 2026 AtlasOfSouls
using UnityEngine;
using UnityEngine.UI;

namespace VogsBingoMod.UI
{
    internal class UIGoal : MonoBehaviour
    {
        internal UIGoalColors goalColors;
        internal int slotIndex = -1;
        UIText? goalText;
        bool _isHighlighted = false;
        internal bool isHighlighted {get => _isHighlighted; set{if (value != _isHighlighted){_isHighlighted = value; this.UpdateHighlightStatus();}}}
        Image imageComponent => this.gameObject.GetComponent<Image>();

        internal void SetGoalName(string goalName)
        {
            if (goalText == null)
            {
                goalText = this.gameObject.GetComponentInChildren<UIText>(true);
            }
            goalText.SetText(goalName);
        }

        internal void MarkGoal(int colorID)
        {
            VogsBingoModPlugin.LogInfo($"Playing sound for goal mark \"{goalText}\"");
            if (colorID == GoalColors.myColorID)
            {
                AudioHelper.Instance.PlayTeamMarkSound();
                UICanvas.GetInstance().UpdateGoalMarkTime();
            } else
            {
                AudioHelper.Instance.PlayOpponentMarkSound();
            }
            goalColors.AddColor(colorID);
            this.UpdateTextColor();
        }

        internal void UnmarkGoal(int colorID)
        {
            goalColors.RemoveColor(colorID);
            this.UpdateTextColor();
        }

        internal void SetColors(int[] colorIDs)
        {
            goalColors.SetColors(colorIDs);
            this.UpdateTextColor();
        }

        internal void ResetColors()
        {
            goalColors.ResetColors();
            this.UpdateTextColor();
        }

        internal bool HasColor(int colorID)
        {
            return goalColors.HasColor(colorID);
        }

        internal void OnLeftClick()
        {
            UIHelper.MarkGoal(slotIndex, HasColor(GoalColors.myColorID));
        }

        internal void OnRightClick()
        {
            isHighlighted = !isHighlighted;
        }

        void UpdateHighlightStatus()
        {
            if (isHighlighted)
            {
                TextureHandler.SetSprite(TextureHandler.standardBackgroundHighlightName, this.imageComponent);
            } else
            {
                TextureHandler.SetSprite(TextureHandler.standardBackgroundName, this.imageComponent);
            }
        }

        internal void SetPosition(int xPos, int yPos)
        {
            this.gameObject.GetComponent<RectTransform>().anchoredPosition = Vector2.right * xPos + Vector2.up * yPos;
        }

        internal void UpdateTextColor()
        {
            if (goalText == null)
            {
                return;
            }
            Color textColor;
            if (this.HasColor(GoalColors.myColorID))
            {
                textColor = new(0, 1, 0);
            } else
            {
                textColor = Color.white;
            }
            goalText.textComponent.color = new Color(textColor.r, textColor.g, textColor.b, UICanvas.GetInstance().CurrentTextOpacity);
        }
    }
}
