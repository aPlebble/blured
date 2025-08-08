using System.Collections.Generic;
using UnityEngine;

public class AlternatingBlocks : MonoBehaviour
{
    private float colourChanger = 1f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ShowBlue_HideRed();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetButtonDown("Jump"))
        {
            colourChanger = colourChanger * -1f;
            Debug.Log(colourChanger);
            if (colourChanger == 1f)
            {
                ShowBlue_HideRed();
            }
            if (colourChanger == -1f)
            {
                ShowRed_HideBlue();
            }
        }
       

    }
    void ShowBlue_HideRed()
    {
        GameObject[] blueObjects = FindGameObjectsWithTagIncludeInactive("Blue");
        GameObject[] redObjects = FindGameObjectsWithTagIncludeInactive("Red");

        foreach (GameObject obj in blueObjects)
        {
            obj.SetActive(true);
        }

        foreach (GameObject obj in redObjects)
        {
            obj.SetActive(false);
        }
    }

    void ShowRed_HideBlue()
    {
        GameObject[] blueObjects = FindGameObjectsWithTagIncludeInactive("Blue");
        GameObject[] redObjects = FindGameObjectsWithTagIncludeInactive("Red");

        foreach (GameObject obj in blueObjects)
        {
            obj.SetActive(false);
        }

        foreach (GameObject obj in redObjects)
        {
            obj.SetActive(true);
        }
    }
    private GameObject[] FindGameObjectsWithTagIncludeInactive(string tag)
    {
        List<GameObject> matchingObjects = new List<GameObject>();
        GameObject[] allObjects = Resources.FindObjectsOfTypeAll<GameObject>();

        foreach (GameObject obj in allObjects)
        {
            // Exclude prefabs and assets not in the scene
            if (obj.CompareTag(tag) && obj.hideFlags == HideFlags.None && obj.scene.IsValid())
            {
                matchingObjects.Add(obj);
            }
        }

        return matchingObjects.ToArray();
    }

}
