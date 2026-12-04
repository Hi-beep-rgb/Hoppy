using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SFXSliderScript : MonoBehaviour
{
    [SerializeField] Slider volumeSFXSlider;
    [SerializeField] AudioSource sfxSource;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (!PlayerPrefs.HasKey("sfxVolume"))
        {
            PlayerPrefs.SetFloat("sfxVolume", 1);
            Load();
        }
        else
        {
            Load();
        }
    }

    public void Update()
    {
        //Debug.Log(PlayerPrefs.GetFloat("sfxVolume"));
    }

    public void ChangeVolume()
    {
        //AudioListener.volume = volumeSFXSlider.value;
        sfxSource.volume = volumeSFXSlider.value;
        Save();
    }

    private void Load()
    {
        volumeSFXSlider.value = PlayerPrefs.GetFloat("sfxVolume");
    }

    private void Save()
    {
        PlayerPrefs.SetFloat("sfxVolume", volumeSFXSlider.value);
    }
}
