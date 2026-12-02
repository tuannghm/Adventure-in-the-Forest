using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class Setting_Manager : MonoBehaviour
{
    public Slider masterVol, ambientVol, SFXVol, sensivity;
    public AudioMixer audioMixer;
    public camera_moving camera;

    //Set setting values from the Menu scene to the Game scene
    private void Start()
    {
        if (audioMixer.GetFloat("MasterVol", out float masterValue))
            masterVol.value = masterValue;

        if (audioMixer.GetFloat("AmbientVol", out float ambientValue))
            ambientVol.value = ambientValue;

        if (audioMixer.GetFloat("SFXVol", out float sfxValue))
            SFXVol.value = sfxValue;
    }

    public void ChangeMasterVol()
    {
        audioMixer.SetFloat("MasterVol", masterVol.value);
    }
    public void ChangeAmbientVol()
    {
        audioMixer.SetFloat("AmbientVol", ambientVol.value);
    }
    public void ChangeSFXVol()
    {
        audioMixer.SetFloat("SFXVol", SFXVol.value);
    }

    public void Sensivity()
    {
        camera.ChangeSensitivity(sensivity.value);
    }
}
