using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class OrchestraSaveData
{
    public List<InstrumentSaveData> instruments = new();
}

[Serializable]
public class InstrumentSaveData
{
    public string deviceName;

    public Vector3 position;
    public Quaternion rotation;

    public float volume;
    public float pitch;
    public float stereoPan;
    public float spatialBlend;

    public bool bassEnabled;
    public bool midEnabled;
    public bool trebleEnabled;

    public bool isMuted;
    public bool isSolo;
}