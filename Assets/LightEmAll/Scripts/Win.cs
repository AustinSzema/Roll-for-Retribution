using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Serialization;

public class Win : MonoBehaviour
{
    private Model model;

    [SerializeField] private GameObject winText;
    private void Awake()
    {
        model = Model.Instance;
    }
    // Get the main camera
    [SerializeField] private Camera mainCamera;

    // Reference to the particle prefab
    [SerializeField] private GameObject winParticlePrefab;

    private AudioManager _audioManager;

    
    private bool playWinParticles = true;
    
    private void Start()
    {
        _audioManager = AudioManager.Instance;
    }



    // Update is called once per frame
    void Update()
    {
        if (model.theGameIsOver)
        {
            if (playWinParticles) // this sucks
            {
                mainCamera = FindObjectOfType<Camera>(); // idiot

                // Define the viewport position for the lower edge center (x: 0.5, y: 0)
                Vector3 lowerEdgeViewportPos = new Vector3(0.5f, 0f, mainCamera.nearClipPlane);

                // Convert the viewport position to world position
                Vector3 lowerEdgeWorldPos = mainCamera.ViewportToWorldPoint(lowerEdgeViewportPos);

                // Output the lower edge world position
                Debug.Log("Lower edge of the screen in world coordinates: " + lowerEdgeWorldPos);

                if (!stopCoroutine)
                {
                    StartCoroutine(PlayParticles());                
                }
            }
            
        }else{
            winText.SetActive(false);
        }
    }

    private bool stopCoroutine = false;
    
    private IEnumerator PlayParticles() // this entire thing should be abstracted to take in common parameters. Do not repeat this much code
    {
        GenerateParticles(0f);
        GenerateParticles(0.25f);
        GenerateParticles(0.5f);
        GenerateParticles(0.75f);
        GenerateParticles(1f);

        stopCoroutine = true;
        
        yield return new WaitForSeconds(winParticlePrefab.GetComponent<ParticleSystem>().main.duration);
        winText.SetActive(true);
        playWinParticles = false;

    }

    private void GenerateParticles(float xPos)
    {
        // Define the viewport positions for the lower edge corners and center
        Vector3 viewportPos = new Vector3(Mathf.Clamp01(xPos), 0f, mainCamera.nearClipPlane);

        // Convert the viewport positions to world positions
        Vector3 worldPos = mainCamera.ViewportToWorldPoint(viewportPos);

        // Adjust for particle distance
        worldPos.y -= 2f;

        // Adjust the z position to the camera's position if needed
        worldPos.z = mainCamera.transform.position.z;

        // Instantiate particles at the calculated positions
        GameObject winParticles = Instantiate(winParticlePrefab, worldPos, winParticlePrefab.transform.rotation);
        winParticles.GetComponent<ParticleSystem>().Play();
    }
}
