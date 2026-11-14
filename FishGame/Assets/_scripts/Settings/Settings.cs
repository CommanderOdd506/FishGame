using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class Settings : MonoBehaviour
{
    public static Settings instance;

    [SerializeField] private AudioMixer mainMixer;
    [SerializeField] private CameraOrbit cameraOrbit;

    // Keys - keep them in one place so you don't typo them

    [SerializeField] private Slider masterSlider;
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider sfxSlider;
    [SerializeField] private Slider senSlider;

    private const string MasterVolumeKey = "MasterVolume";
    private const string MusicVolumeKey = "MusicVolume";
    private const string SfxVolumeKey = "SfxVolume";
    private const string SensKey = "Sens";

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }

        senSlider.onValueChanged.AddListener(v => Debug.Log($"Sens slider -> {v}", senSlider));
    }

    private void Start()
    {
        LoadSettings();
    }

    public void LoadSettings()
    {
        LoadMasterVolume();
        LoadMusicVolume();
        LoadSfxVolume();
        LoadSens();
    }

    //Audio

    public void SetMasterVolume()
    {
        float masterVolume = masterSlider.value;

        float clampedValue = Mathf.Clamp(masterVolume, 0.0001f, 1f); // avoid log(0)
        float volumeInDecibels = Mathf.Log10(clampedValue) * 20f;

        mainMixer.SetFloat(MasterVolumeKey, volumeInDecibels);
        PlayerPrefs.SetFloat(MasterVolumeKey, masterVolume);
        PlayerPrefs.Save();
    }

    public void SetMusicVolume()
    {
        float musicVolume = musicSlider.value;

        float clampedValue = Mathf.Clamp(musicVolume, 0.0001f, 1f); // avoid log(0)
        float volumeInDecibels = Mathf.Log10(clampedValue) * 20f;

        mainMixer.SetFloat(MusicVolumeKey, volumeInDecibels);
        PlayerPrefs.SetFloat(MusicVolumeKey, musicVolume);
        PlayerPrefs.Save();
    }

    public void SetSfxVolume()
    {
        float sfxVolume = sfxSlider.value;

        float clampedValue = Mathf.Clamp(sfxVolume, 0.0001f, 1f); // avoid log(0)
        float volumeInDecibels = Mathf.Log10(clampedValue) * 20f;

        mainMixer.SetFloat(SfxVolumeKey, volumeInDecibels);
        PlayerPrefs.SetFloat(SfxVolumeKey, sfxVolume);
        PlayerPrefs.Save();
    }

    public void SetCameraSensitivity()
    {
        float newSens = senSlider.value;

        cameraOrbit.SetSensitiviy(newSens);
        PlayerPrefs.SetFloat(SensKey, newSens);
        PlayerPrefs.Save();
    }


    public void LoadMasterVolume()
    {
        float masterVolume = PlayerPrefs.GetFloat(MasterVolumeKey, 1f); // 1f = default if never saved

        float clampedValue = Mathf.Clamp(masterVolume, 0.0001f, 1f); // avoid log(0)
        float volumeInDecibels = Mathf.Log10(clampedValue) * 20f;
        mainMixer.SetFloat(MasterVolumeKey, volumeInDecibels);
        masterSlider.value = masterVolume;
    }

    public void LoadMusicVolume()
    {
        float musicVolume = PlayerPrefs.GetFloat(MusicVolumeKey, 1f); // 1f = default if never saved

        float clampedValue = Mathf.Clamp(musicVolume, 0.0001f, 1f); // avoid log(0)
        float volumeInDecibels = Mathf.Log10(clampedValue) * 20f;
        mainMixer.SetFloat(MusicVolumeKey, volumeInDecibels);
        musicSlider.value = musicVolume;
    }

    public void LoadSfxVolume()
    {
        float sfxVolume = PlayerPrefs.GetFloat(SfxVolumeKey, 1f); // 1f = default if never saved

        float clampedValue = Mathf.Clamp(sfxVolume, 0.0001f, 1f); // avoid log(0)
        float volumeInDecibels = Mathf.Log10(clampedValue) * 20f;
        mainMixer.SetFloat(SfxVolumeKey, volumeInDecibels);
        sfxSlider.value = sfxVolume;
    }

    public void LoadSens()
    {
        float sensValue = PlayerPrefs.GetFloat(SensKey, .7f);

        Debug.Log($"LoadSens: {sensValue}", senSlider);

        cameraOrbit.SetSensitiviy(sensValue);
        senSlider.value = sensValue;
    }
}
