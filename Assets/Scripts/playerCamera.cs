using Mono.Cecil.Cil;
using NUnit.Framework;
using System;
using System.Linq;
using Unity.VectorGraphics;
using UnityEditor;
using UnityEngine;


public class playerCamera : MonoBehaviour //This whole thing doesn't work yet. Fix
{
    public Camera MainCamera;
    private object[] totalObjects;
    private object[] objectsToMakeInvisible;
    private int totalObjectsInt;

    void Start()
    {
        totalObjects = FindObjectsByType(typeof(Transform), FindObjectsSortMode.None);
        for (int i = 0; i < totalObjects.Length; i++)
        {
            totalObjectsInt++;

            if (GameObject.FindWithTag("invisibleToPlayerCamera"))
            {
                objectsToMakeInvisible.Append(GameObject.FindWithTag("1"));
            }
        }
        print(objectsToMakeInvisible);
        print(totalObjectsInt + " gameObjects loaded in scene."); //For development purposes, can remove later
    }
}
