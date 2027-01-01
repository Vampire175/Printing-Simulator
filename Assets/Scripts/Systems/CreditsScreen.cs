using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace VampireStudios.Systems{
public class CreditsScreen : MonoBehaviour
{
    [Header("Add names here in the Inspector")]
    [SerializeField] private string[] testerNames = new string[0];
    [SerializeField] private string[] specialThanksNames = { "Android-PowerUser" };

    [Header("UI references (already assigned)")]
    [SerializeField] private TMP_Text testersText;
    [SerializeField] private TMP_Text specialThanksText;
    [SerializeField] private ScrollRect scrollRect;

    private void OnEnable()
    {
        testersText.text = BuildList(testerNames);
        specialThanksText.text = BuildList(specialThanksNames);

        // Start from the top every time the screen opens (the content is pivoted at its top).
        scrollRect.StopMovement();
        scrollRect.content.anchoredPosition = Vector2.zero;
    }

    private static string BuildList(string[] names)
    {
        var lines = new List<string>();
        foreach (var entry in names)
        {
            if (!string.IsNullOrWhiteSpace(entry))
                lines.Add(entry.Trim());
        }
        return lines.Count > 0 ? string.Join("\n", lines) : "Coming soon";
    }
}
}