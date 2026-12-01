using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.Audio;
using UnityEngine.Rendering;
using UnityEngine.UI;

public class MenuManager : MonoBehaviour
{
    public TextMeshProUGUI volumeText;
    public bool isMuted;
    public float volume = .5f;
    public Slider volumeSlider;
    public static MenuManager Instance;

    public void Awake()
    {
        if(Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        volumeSlider.value = volume;
    }
    public void ToggleMute(bool mute)
    {
        AudioListener.volume = mute ? 0 : 1;
        
        isMuted = mute;
    }
    
    public void SetVolume(float desiredVolume)
    {
        volume = desiredVolume;
        volumeText.text = $"Volume: {(desiredVolume * 100).ToString(format: "F0")}%";
        
        if(isMuted) return;
        AudioListener.volume = desiredVolume;
    }
    void Start()
    {
        
    }

    public void LoadScene(int sceneIndex)
    {
        SceneManager.LoadScene(sceneIndex);
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
