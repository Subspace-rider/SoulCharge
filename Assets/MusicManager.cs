using UnityEngine;

public class MusicManager : MonoBehaviour
{
    public static MusicManager Instance;
    //[SerializeField]public AudioSource sourceA;
    //[SerializeField]public AudioSource sourceB;
    //[SerializeField]private float fadeDuration = 1.5f;
    public void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
