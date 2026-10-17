using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class solvableCubeRotator : MonoBehaviour
{
    private enum FacesEnum
    {
        Up,
        Down,
        Left,
        Right,
        Front,
        Back
    }
    
    private Dictionary<FacesEnum, GameObject> cubeFaces = new();
    private Dictionary<FacesEnum, List<GameObject>> cubeParts = new();
    void Awake()
    {
        foreach (Transform child in transform)
        {
            
        }
        
       foreach (var face in Enum.GetValues(typeof(FacesEnum))) 
       {
            string faceName = face.ToString();
            GameObject faceObject = transform.Find(faceName)?.gameObject;
            if (faceObject != null) cubeFaces[(FacesEnum)face] = faceObject;
       }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            
        }
    }
}
