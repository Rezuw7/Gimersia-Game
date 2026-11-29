using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StatusIndicatorRandomizer : MonoBehaviour
{
    [Header("Container Baris di MissionTargetPanel")]
    [SerializeField] private Transform redBar;
    [SerializeField] private Transform yellowBar;
    [SerializeField] private Transform greenBar;

    [Header("Batas Kotak Putih (Maksimal 4)")]
    [SerializeField] private int maxPerRow = 4;
    [SerializeField] private int minTotalBoxes = 6;

    private IEnumerator Start()
    {
        yield return null;
        RandomizeNow();
    }

    [ContextMenu("Randomize Now")]
    public void RandomizeNow()
    {
        if (redBar == null || yellowBar == null || greenBar == null)
            return;

        int redCount = Random.Range(0, maxPerRow + 1);
        int yellowCount = Random.Range(0, maxPerRow + 1);
        int greenCount = Random.Range(0, maxPerRow + 1);

        int guard = 0;
        while ((redCount + yellowCount + greenCount) < minTotalBoxes && guard < 30)
        {
            guard++;
            int pick = Random.Range(0, 3);
            if (pick == 0 && redCount < maxPerRow) redCount++;
            else if (pick == 1 && yellowCount < maxPerRow) yellowCount++;
            else if (pick == 2 && greenCount < maxPerRow) greenCount++;
        }

        SetBarBoxes(redBar, redCount);
        SetBarBoxes(yellowBar, yellowCount);
        SetBarBoxes(greenBar, greenCount);
    }

    private void SetBarBoxes(Transform barContainer, int activeCount)
    {
        GameObject template = null;
        List<GameObject> slots = new List<GameObject>();

        for (int i = 0; i < barContainer.childCount; i++)
        {
            Transform child = barContainer.GetChild(i);
            if (child.name.Contains("Icon"))
                continue;

            if (template == null)
                template = child.gameObject;

            if (child.gameObject == template && !child.name.Contains("Clone") && !child.gameObject.activeSelf)
                continue;

            slots.Add(child.gameObject);
        }

        if (template == null)
            return;

        while (slots.Count < activeCount)
        {
            GameObject newSlot = Instantiate(template, barContainer);
            slots.Add(newSlot);
        }

        for (int i = 0; i < slots.Count; i++)
        {
            if (slots[i] != null)
                slots[i].SetActive(i < activeCount);
        }
    }
}