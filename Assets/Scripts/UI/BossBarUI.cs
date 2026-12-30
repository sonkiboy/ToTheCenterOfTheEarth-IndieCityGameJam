using System;
using System.Collections;
using System.Linq;
using System.Web;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class BossBarUI : MonoBehaviour
{
    Animator animator;
    TextMeshProUGUI bossNameText;
    [SerializeField] Image[] healthSegments = new Image[10];
    private int currentSegmentIndex = 9;


    [SerializeField] float shakeDistance = 3f;
    [SerializeField] AnimationCurve shakeCurve;
    bool isShakingLeft = false;
    bool isBossFightActive = false;
    int currentBossStartHP = 0;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animator = GetComponent<Animator>();
        bossNameText = transform.Find("BossName").GetComponent<TextMeshProUGUI>();

        Transform segmentsObj = transform.Find("Segments");

        healthSegments = new Image[segmentsObj.transform.childCount];

        for (int i = healthSegments.Length - 1; i >= 0 ; i--)
        {
            healthSegments[i] = segmentsObj.GetChild(i).GetComponent<Image>();
            healthSegments[i].material = new Material(healthSegments[i].material);
        }

        //healthSegments.Reverse();
        //Array.Reverse(healthSegments);
        //GameManager.Instance.InputManager.FireInput.performed += OnBossHealthChanged;
        //StartCoroutine(StartSequence());
    }

    

    IEnumerator StartSequence(Enemy boss)
    {
        Debug.Log("Hit boss bar");
        bossNameText.text = "";
        foreach (Image segment in healthSegments)
        {
            segment.gameObject.SetActive(false);
            segment.material.SetFloat("_Intensity", 0f);
            segment.transform.localPosition = new Vector3(0, segment.transform.localPosition.y, 0);
        }
        yield return new WaitForSeconds(2f);
        foreach(Image segment in healthSegments)
        {
            segment.gameObject.SetActive(true);
            yield return new WaitForSeconds(.1f);
        }

        boss.OnEnemyDamaged += OnBossHealthChanged;
        boss.OnEnemyDeath += OnBossEnd;

        string refinedname = boss.name.Replace(" ", "\n ");
        yield return null;
        
        char[] txtArray = refinedname.ToCharArray();
        foreach (char letter in txtArray)
        {
            bossNameText.text += letter;

            yield return new WaitForSeconds(.05f);
        }



        yield return null;
    }


    public void OnBossStarted(object sender, Enemy boss)
    {
        if (isBossFightActive == false)
        {
            isBossFightActive = true;
            currentBossStartHP = boss.Health;
            currentSegmentIndex = 9;
            StartCoroutine(StartSequence(boss));
            

            animator.SetTrigger("MoveOn");

        }

    }

    //int calculatedSegment = 9;
    public void OnBossHealthChanged(object sender, Enemy boss)
    {
        
        if(boss.Health > 0) 
        {
            
            int healthSegment = (boss.Health -1) * 10 / currentBossStartHP;
            Debug.Log($"BossBar setting to segmetn {healthSegment}");

            if (currentSegmentIndex != healthSegment)
            {
                

                for (int i = 9; i > healthSegment ; i--)
                {
                    if (i == healthSegment + 1)
                    {
                        StartCoroutine(DestroySegment(healthSegments[i], isShakingLeft));
                        Debug.Log($"killing {i}");

                    }
                    else
                    {
                        healthSegments[i].gameObject.SetActive(false);
                        Debug.Log($"dEACTIVIATING {i}");

                    }


                }
                currentSegmentIndex = healthSegment;
            }
            //calculatedSegment--;

            isShakingLeft = !isShakingLeft;
            StartCoroutine(ShakeSegment(healthSegments[currentSegmentIndex], isShakingLeft));

        }
        else
        {
            StartCoroutine(DestroySegment(healthSegments[0], isShakingLeft));
            boss.OnEnemyDamaged -= OnBossHealthChanged;

        }


    }

    public void OnBossEnd(object sender, Enemy boss)
    {
        animator.SetTrigger("MoveOff");
        boss.OnEnemyDamaged -= OnBossHealthChanged;
        boss.OnEnemyDeath -= OnBossEnd;

        isBossFightActive = false;
    }

    IEnumerator ShakeSegment(Image segment, bool isLeft)
    {
        int animStepCount = 5;
        CanvasRenderer flashRend = segment.GetComponent<CanvasRenderer>();
        flashRend.GetMaterial().SetFloat("_Intensity", 1f);

        // shake left
        if (isLeft)
        {
            for (int i = 0; i < animStepCount; i++)
            {
                if (isShakingLeft != isLeft || segment.isActiveAndEnabled == false) break;
                
                segment.transform.localPosition = new Vector3(shakeCurve.Evaluate((float)i / (float)animStepCount) * shakeDistance,segment.transform.localPosition.y,0);

                yield return new WaitForFixedUpdate();

            }
            segment.material.SetFloat("_Intensity", 0f);

        }

        // shake right
        else
        {
            for (int i = 0; i < animStepCount; i++)
            {
                if (isShakingLeft != isLeft || segment.isActiveAndEnabled == false) break;

                //segment.localPosition = new Vector3(Mathf.Lerp(0, shakeDistance, (float)i / (float)animStepCount), segment.localPosition.y, 0);
                segment.transform.localPosition = new Vector3(shakeCurve.Evaluate((float)i / (float)animStepCount) * -shakeDistance, segment.transform.localPosition.y, 0);


                yield return new WaitForFixedUpdate();

            }
            segment.material.SetFloat("_Intensity", 0f);

        }

        yield return null;
    }

    IEnumerator DestroySegment(Image segment,bool isLeft)
    {
        int animStepCount = 30;
        CanvasRenderer flashRend = segment.GetComponent<CanvasRenderer>();
        flashRend.GetMaterial().SetFloat("_Intensity", 1f);

        // shake left
        if (isLeft)
        {
            for (int i = 0; i < animStepCount; i++)
            {
                
                segment.transform.localPosition = new Vector3(shakeCurve.Evaluate((float)i / ((float)animStepCount*2f)) * (shakeDistance*3), segment.transform.localPosition.y, 0);

                yield return new WaitForFixedUpdate();

            }

        }

        // shake right
        else
        {
            for (int i = 0; i < animStepCount; i++)
            {

                //segment.localPosition = new Vector3(Mathf.Lerp(0, shakeDistance, (float)i / (float)animStepCount), segment.localPosition.y, 0);
                segment.transform.localPosition = new Vector3(shakeCurve.Evaluate((float)i / ((float)animStepCount*2)) * -(shakeDistance * 3), segment.transform.localPosition.y, 0);


                yield return new WaitForFixedUpdate();

            }

        }
        segment.gameObject.SetActive(false);
        yield return null;
    }

}
