using System.IO;
using UnityEngine;
using System.Collections.Generic;

public class SaveManager : MonoBehaviour
{
    private string savePath;

    private void Awake()
    {
        savePath = Path.Combine(
            Application.persistentDataPath,
            "OrchestraSave.json");

        Debug.Log("Save Path: " + savePath);
    }

    public void SaveOrchestra()
    {
        OrchestraSaveData saveData = new OrchestraSaveData();

        AudioSphereManager[] orbs = FindObjectsByType<AudioSphereManager>();

        foreach (AudioSphereManager orb in orbs)
        {
            AudioSourceData source = orb.SourceData;
            InstrumentSaveData instrument = new InstrumentSaveData();

            instrument.deviceName = source.deviceName;
            Debug.Log($"{source.deviceName} | Orb Pos = {orb.transform.position}");

            instrument.position = orb.transform.position;
            instrument.rotation = orb.transform.rotation;

            instrument.volume = source.volume;
            instrument.pitch = source.pitch;
            instrument.stereoPan = source.stereoPan;
            instrument.spatialBlend = source.spatialBlend;

            instrument.bassEnabled = source.bassEnabled;
            instrument.midEnabled = source.midEnabled;
            instrument.trebleEnabled = source.trebleEnabled;

            instrument.isMuted = source.isMuted;
            instrument.isSolo = source.isSolo;

            saveData.instruments.Add(instrument);
        }

        string json = JsonUtility.ToJson(saveData, true);

        File.WriteAllText(savePath, json);

        Debug.Log("Saved Orchestra");
    }

    public void LoadOrchestra()
    {
        if (!File.Exists(savePath))
        {
            Debug.Log("No save file found.");
            return;
        }

        string json = File.ReadAllText(savePath);

        OrchestraSaveData saveData =
            JsonUtility.FromJson<OrchestraSaveData>(json);

        AudioSphereManager[] orbs = FindObjectsByType<AudioSphereManager>();

        foreach (AudioSphereManager orb in orbs)
        {
            AudioSourceData source = orb.SourceData;

            foreach (InstrumentSaveData instrument in saveData.instruments)
            {
                if (instrument.deviceName != source.deviceName)
                    continue;

                orb.transform.position = instrument.position;
                orb.transform.rotation = instrument.rotation;

                orb.SetHomePosition(instrument.position);

                source.volume = instrument.volume;
                source.pitch = instrument.pitch;
                source.stereoPan = instrument.stereoPan;
                source.spatialBlend = instrument.spatialBlend;

                source.bassEnabled = instrument.bassEnabled;
                source.midEnabled = instrument.midEnabled;
                source.trebleEnabled = instrument.trebleEnabled;

                source.isMuted = instrument.isMuted;
                source.isSolo = instrument.isSolo;

                if (source.audioSource != null)
                {
                    source.audioSource.volume = source.volume;
                    source.audioSource.pitch = source.pitch;
                    source.audioSource.panStereo = source.stereoPan;
                    source.audioSource.spatialBlend = source.spatialBlend;
                }

                break;
            }
        }

        Debug.Log("Orchestra loaded.");
    }
}