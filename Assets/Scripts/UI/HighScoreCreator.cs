using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class HighScoreCreator : MonoBehaviour
{
    #region Obj and Comp

    [SerializeField] GameObject Selector;
    [SerializeField] Image[] LetterRenderers;

    [SerializeField] Sprite[] LetterSprites;

    [SerializeField] GameObject LeaderBoardObj;
    LeaderBoard leaderBoard;

    TextMeshProUGUI scoreFrontText;
    TextMeshProUGUI scoreBackText;

    #endregion



    public AK.Wwise.Event StopAllSound;

    public int score = 100;

    int selectedIcon = 0;
    int selectedCharacter = 0;


    string _score = "000000";
    string HighScoreText
    {
        set
        {
            _score = value;
            scoreBackText.text = value;
            scoreFrontText.text = value;
        }
        get { return _score; }
    }

    private void Awake()
    {
        GameManager.Instance.InputManager.UIMoveInput.performed += InputNavigate;
        GameManager.Instance.InputManager.UIHeldMoveInput.performed += OnNavigateHeld;
        GameManager.Instance.InputManager.MenuInput.performed += EnterName;
        leaderBoard = LeaderBoardObj.GetComponent<LeaderBoard>();
        scoreBackText = transform.Find("Score").GetComponent<TextMeshProUGUI>();
        scoreFrontText = scoreBackText.transform.Find("Score").GetComponent<TextMeshProUGUI>();
    }

    private void Start()
    {

        score = GameManager.Instance.CurrentTreasure;
        HighScoreText = score.ToString();



        char[] nameArray = GameManager.Instance.GameOptions.LastHighscoreName.ToCharArray();
        for (int i = 0; i < LetterRenderers.Length; i++)
        {
            LetterRenderers[i].sprite = GetSpriteFromLetter(nameArray[i].ToString());
        }
    }

    private void OnDisable()
    {
        GameManager.Instance.InputManager.MenuInput.performed -= RestartGame;
        GameManager.Instance.InputManager.UIHeldMoveInput.performed -= OnNavigateHeld;


    }
    void InputNavigate(InputAction.CallbackContext context)
    {
        Vector2 direction = context.ReadValue<Vector2>();

        float threshHold = .5f;

        // if left or right, change which letter is selected
        if (direction.x > threshHold || direction.x < -threshHold)
        {
            if (direction.x > 0)
            {
                if (selectedIcon + 1 >= LetterRenderers.Length)
                {
                    selectedIcon = 0;
                }
                else
                {
                    selectedIcon++;
                }


            }
            else if (direction.x < 0)
            {
                if (selectedIcon - 1 <= -1)
                {
                    selectedIcon = LetterRenderers.Length - 1;
                }
                else
                {
                    selectedIcon--;
                }
            }

            selectedCharacter = GetIndexOfLetterSprite(LetterRenderers[selectedIcon].sprite);

            Selector.transform.position = LetterRenderers[selectedIcon].rectTransform.position;
        }

        // else if the input is up or down, 
        else if (direction.y > threshHold || direction.y < -threshHold)
        {
            if (direction.y > 0)
            {
                if (selectedCharacter + 1 >= LetterSprites.Length)
                {
                    selectedCharacter = 0;

                }
                else
                {
                    selectedCharacter++;
                }

            }
            else if (direction.y < 0)
            {
                if (selectedCharacter - 1 == -1)
                {
                    selectedCharacter = LetterSprites.Length - 1;

                }
                else
                {
                    selectedCharacter--;
                }

            }

            //if (selectedIcon != LetterRenderers.Length - 1)
            //{
            LetterRenderers[selectedIcon].sprite = LetterSprites[selectedCharacter];
            //}
        }


    }

    void OnNavigateHeld(InputAction.CallbackContext context)
    {
        Debug.Log("Held Hit");
        StartCoroutine(ScrollLetter(context.ReadValue<Vector2>()));
    }

    IEnumerator ScrollLetter(Vector2 direction)
    {
        while (GameManager.Instance.InputManager.UIHeldMoveInput.IsPressed())
        {
            float threshHold = .5f;

            // if left or right, change which letter is selected
            if (direction.x > threshHold || direction.x < -threshHold)
            {
                if (direction.x < 0)
                {
                    if (selectedIcon + 1 >= LetterRenderers.Length)
                    {
                        selectedIcon = 0;
                    }
                    else
                    {
                        selectedIcon++;
                    }


                }
                else if (direction.x > 0)
                {
                    if (selectedIcon - 1 <= -1)
                    {
                        selectedIcon = LetterRenderers.Length - 1;
                    }
                    else
                    {
                        selectedIcon--;
                    }
                }

                selectedCharacter = GetIndexOfLetterSprite(LetterRenderers[selectedIcon].sprite);

                Selector.transform.position = LetterRenderers[selectedIcon].rectTransform.position;
            }

            // else if the input is up or down, 
            else if (direction.y > threshHold || direction.y < -threshHold)
            {
                if (direction.y > 0)
                {
                    if (selectedCharacter + 1 >= LetterSprites.Length)
                    {
                        selectedCharacter = 0;

                    }
                    else
                    {
                        selectedCharacter++;
                    }

                }
                else if (direction.y < 0)
                {
                    if (selectedCharacter - 1 == -1)
                    {
                        selectedCharacter = LetterSprites.Length - 1;

                    }
                    else
                    {
                        selectedCharacter--;
                    }

                }

                //if (selectedIcon != LetterRenderers.Length - 1)
                //{
                LetterRenderers[selectedIcon].sprite = LetterSprites[selectedCharacter];
                //}
            }
            yield return new WaitForSeconds(.1f);
        }
    }

    int GetIndexOfLetterSprite(Sprite sprite)
    {
        for (int i = 0; i < LetterSprites.Length; i++)
        {
            if (LetterSprites[i].name == sprite.name)
            {
                return i;
            }


        }
        return 0;
    }

    string GetStrOfLetterSprite(Sprite sprite)
    {
        for (int i = 0; i < LetterSprites.Length; i++)
        {
            if (LetterSprites[i].name == sprite.name)
            {
                char[] nameArray = sprite.name.ToCharArray();

                return nameArray[nameArray.Length - 1].ToString();
            }


        }
        return "A";
    }

    Sprite GetSpriteFromLetter(string letter)
    {
        Debug.Log($"finding {letter}");

        char[] nameArray;

        for (int i = 0; i < LetterSprites.Length; i++)
        {
            nameArray = LetterSprites[i].name.ToCharArray();
            Debug.Log($"comparing sent {letter.ToLower()} with list item {nameArray[nameArray.Length - 1].ToString().ToLower()}");
            if (nameArray[nameArray.Length - 1].ToString().ToLower() == letter.ToLower())
            {
                return LetterSprites[i];

            }


        }
        return LetterSprites[0];
    }

    void EnterName(InputAction.CallbackContext contex)
    {

        string playerName = string.Empty;

        for (int i = 0; i < 4; i++)
        {
            playerName += GetStrOfLetterSprite(LetterRenderers[i].sprite);
        }

        GameManager.Instance.GameOptions.LastHighscoreName = playerName;
        //Debug.Log($"Writing {playerName} to the scoreboard with score {score}");
        score = GameManager.Instance.CurrentTreasure;
        StartCoroutine(leaderBoard.InsertNewScore(playerName, score));


        leaderBoard.Board.SetActive(true);


        gameObject.transform.localPosition = Vector2.up * 400;

        GameManager.Instance.InputManager.UIMoveInput.performed -= InputNavigate;
        GameManager.Instance.InputManager.UIHeldMoveInput.performed -= OnNavigateHeld;

        GameManager.Instance.InputManager.MenuInput.performed -= EnterName;
        GameManager.Instance.InputManager.MenuInput.performed += RestartGame;



    }

    private void RestartGame(InputAction.CallbackContext contex)
    {

        GameManager.Instance.InputManager.MenuInput.performed -= RestartGame;

        SceneManager.LoadScene("MainMenu");
    }




}
