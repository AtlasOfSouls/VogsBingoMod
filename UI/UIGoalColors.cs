/// author: AtlasOfSouls
/// © 2026 AtlasOfSouls
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace VogsBingoMod.UI
{
    internal class UIGoalColors : MonoBehaviour
    {
        Texture2D? texture;
        Texture2D Texture => texture != null ? texture : texture = this.gameObject.GetComponent<Image>().sprite.texture;
        List<int> currentColorIDs = new List<int>();

        internal void AddColor(int colorID)
        {
            VogsBingoModPlugin.LogInfo($"Trying to add color {GoalColors.IDToName(colorID)} to the goal");
            if (currentColorIDs.BinarySearch(colorID) < 0){
                currentColorIDs.Add(colorID);
                currentColorIDs.Sort();
                RefreshColors();
            }
        }

        internal void RemoveColor(int colorID)
        {
            currentColorIDs.Remove(colorID);
            RefreshColors();
        }

        internal void SetColors(int[] colorIDs)
        {
            currentColorIDs.Clear();
            foreach (int colorID in colorIDs)
            {
                currentColorIDs.Add(colorID);
                currentColorIDs.Sort();
            }
            RefreshColors();
        }

        internal bool HasColor(int colorID)
        {
            return currentColorIDs.Contains(colorID);
        }

        internal void ResetColors()
        {
            currentColorIDs.Clear();
            TextureHandler.ClearTexture(Texture);
        }

        void RefreshColors()
        {
            if (currentColorIDs.Count <= 0)
            {
                ResetColors();
                return;
            }
            VogsBingoModPlugin.LogInfo($"Starting to loop through the pixel color-setting process");
            int colorSegmentSize = (Texture.width + Texture.height) / currentColorIDs.Count;
            for (int i = 0; i < Texture.width; i++)
            {
                for (int j = 0; j < Texture.height; j++)
                {
                    int colorIndex = ((i + Texture.height - 1 - j) / colorSegmentSize);
                    if (colorIndex >= currentColorIDs.Count)
                    {
                        colorIndex = currentColorIDs.Count-1;
                    }
                    Texture.SetPixel(i, j, GoalColors.colorsList[currentColorIDs[colorIndex]]);
                }
            }
            VogsBingoModPlugin.LogInfo($"About to apply the texture change.");
            Texture.Apply(false);
            VogsBingoModPlugin.LogInfo($"Done applying the texture change.");
        }
    }
}
