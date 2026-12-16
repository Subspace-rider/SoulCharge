using UnityEngine;
using UnityEngine.SceneManagement;
public class Level1Goal : MonoBehaviour
{

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if(other.gameObject.CompareTag("Player"))
        {
            SceneManager.LoadScene("Level 2");
        }
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
