using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.Video;

public class AtractModeUI : MonoBehaviour
{

    public VideoPlayer MoviePlayer;
    public RawImage VideoRenderer;
    public float IdleTime = 60f;

    bool isVideoPlaying = false;
    float timer = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(AtractRoutine());
        GameManager.Instance.InputManager.AnyInput.performed += OnInputHit;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnDestroy()
    {
        GameManager.Instance.InputManager.AnyInput.performed -= OnInputHit;

    }

    public void OnInputHit(InputAction.CallbackContext context)
    {
        if (isVideoPlaying)
        {
            isVideoPlaying = false;

            MoviePlayer.Stop();
            VideoRenderer.enabled=false;
        }
        
            timer = 0;
        
    }

    void PlayVideo()
    {
        MoviePlayer.Play();
        isVideoPlaying =true;
        VideoRenderer.enabled = true;

        
        GameManager.Instance.Player.transform.position = Vector2.zero;
    }

    IEnumerator AtractRoutine()
    {
        while (true)
        {
            if(!isVideoPlaying)
            {
                while(timer < IdleTime)
                {
                    timer += .01f;
                    yield return new WaitForSeconds(.01f);
                }
                PlayVideo();

            }
            yield return null;
        } 
    }
}
