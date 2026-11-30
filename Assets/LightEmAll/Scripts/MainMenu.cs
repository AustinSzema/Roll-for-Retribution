using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{

    private AudioManager _audioManager;
    // Start is called before the first frame update
    void Start()
    {
        _audioManager = AudioManager.Instance;
    }

    private SpriteRenderer[] textSprites;
    
    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            textSprites = FindObjectsOfType<SpriteRenderer>();
            foreach (SpriteRenderer spriteRenderer in textSprites)
            {
                if (spriteRenderer.gameObject.activeInHierarchy && spriteRenderer.name == "Left" || spriteRenderer.name == "Right" || spriteRenderer.name == "Top" || spriteRenderer.name == "Bottom") // strings are evil
                {
                    spriteRenderer.color = Color.yellow;
                    
                }
            }
            StartCoroutine(LoadNextScene(1f));
        }
    }

    private IEnumerator LoadNextScene(float waitTime)
    {
        yield return new WaitForSeconds(waitTime);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }
}
