using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Song: ScriptableObject
{
    public AudioSource track;
    public int beat;
    public int measure;

    public List<int> difficultyDuringSong;
    public List<float> difficultyChangeTimes;
}
