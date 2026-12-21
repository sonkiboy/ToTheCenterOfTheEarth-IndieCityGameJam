using UnityEngine;

public class ArcadeActive : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public bool IsActiveOnArcade = false;
    void Start()
    {
        if(GameManager.Instance.InputManager.isArcade == true)
        {
            
            gameObject.SetActive(IsActiveOnArcade);
        }
        else
        {
            gameObject.SetActive(!IsActiveOnArcade);

            
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
