using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Magic", menuName = "MagicTemplate/Magic", order = 1)]
public class MagicTemplate : ScriptableObject
{
    public enum ElementType
    {
        Fire,
        Lightning,
        Frost,
    }

    public enum CastStyle
    {
        SingleFire,
        Continous
    }

    [Header("Magic Template")]
    [SerializeField] public string spellName;
    [SerializeField] public float damageAmount;
    [SerializeField] public float manaCost;
    [SerializeField] public float fireRate;
    [SerializeField] public GameObject spellPrefab;

    [Header("Spell Properties")]
    [SerializeField] public ElementType elementType;
    [SerializeField] public CastStyle castStyle;
}
