using System.Collections;
using UnityEngine;

public class OverlayUI : MonoBehaviour
{

    #region Stage Titles

    [SerializeField] GameObject CrustStageTitle;
    [SerializeField] GameObject JungleStageTitle;
    [SerializeField] GameObject MachinaStageTitle;

    #endregion

    [SerializeField] GameObject CountdownParent;
    [SerializeField] GameObject PowerUpDials;


    private void Awake()
    {
        PowerUpDials = transform.Find("PowerUpDials").gameObject;
        CountdownParent = transform.Find("CountDownUI").gameObject;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GameManager.Instance.StateChanged += GameOverCheck;
    }

    // Update is called once per frame
    void Update()
    {

    }

    private void OnDisable()
    {
        GameManager.Instance.StateChanged -= GameOverCheck;

    }

    public void StartCountdown()
    {
        StartCoroutine(RunCountdown());
    }

    IEnumerator RunCountdown()
    {
        //GameObject three = CountdownParent.transform.GetChild(0).gameObject;
        //GameObject two = CountdownParent.transform.GetChild(1).gameObject;
        //GameObject one = CountdownParent.transform.GetChild(2).gameObject;
        //GameObject go = CountdownParent.transform.GetChild(3).gameObject;

        //three.SetActive(true);
        GameManager.Instance.StatTracker.TitleAnimator.SetTrigger("CountDown");
        GameManager.Instance.SoundManager.PlayNonDiageticSound("Blip");

        yield return new WaitForSeconds(1);
        //three.SetActive(false);
        //two.SetActive(true);
        GameManager.Instance.SoundManager.PlayNonDiageticSound("Blip");

        yield return new WaitForSeconds(1);
        //two.SetActive(false);
        //one.SetActive(true);
        GameManager.Instance.SoundManager.PlayNonDiageticSound("Blip");

        yield return new WaitForSeconds(1);
        //one.SetActive(false);
        //go.SetActive(true);
        GameManager.Instance.SoundManager.PlayNonDiageticSound("Blip");

        GameManager.Instance.SoundManager.PlayNonDiageticSound(GameManager.Instance.BlockGenerator.Layers[GameManager.Instance.BlockGenerator.CurrentLayerIndex].ThemeMusic + "Start");


        yield return new WaitForSeconds(3);
        //three.SetActive(false);
        //two.SetActive(false);
        //one.SetActive(false);
        //go.SetActive(false);


    }

    public void ShowLevelTitle(int stage)
    {

    }

    public void GameOverCheck(object sender, GameManager.GameStates state)
    {
        if (state == GameManager.GameStates.GameOver)
        {
            PowerUpDials.SetActive(false);
        }
    }
}
