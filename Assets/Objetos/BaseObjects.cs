using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[CreateAssetMenu(menuName = "Itens")]
public class BaseObjects : ScriptableObject
{
    public string ID;
    public Sprite icon;
    public GameObject modelo;
}
