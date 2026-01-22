using UnityEngine;

[CreateAssetMenu(fileName = "SFX", menuName = "WildStore/SFXData")]
public class SFXData : ScriptableObject
{
    public AudioClip clip;
    [Range(0f, 1f)] public float volume = 1.0f;
}
