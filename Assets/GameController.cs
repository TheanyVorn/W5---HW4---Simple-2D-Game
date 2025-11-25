using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameController : MonoBehaviour
{
    Image imgYou;       // your selected image (rock, paper scissor)
    Image imgCom;       // computer selected image (rock, paper scissor)

    TextMeshProUGUI txtResult;     // the result
    
    TextMeshProUGUI scoreYou;      // ScoreYou display
    TextMeshProUGUI scoreCom;      // ScoreCom display

    public Sprite[] choiceSprites; // assign sprites in Inspector: rock, paper, scissors

    int cntYou = 0;     // number you win
    int cntCom = 0;     // number computer win


    private void InitGame()
    {
        imgYou = GameObject.Find("ImgYou").GetComponent<Image>();
        if (imgYou == null) Debug.LogError("ERROR: Could not find ImgYou!");
        
        imgCom = GameObject.Find("ImgCom").GetComponent<Image>();
        if (imgCom == null) Debug.LogError("ERROR: Could not find ImgCom!");

        txtResult = GameObject.Find("SelectBttText").GetComponent<TextMeshProUGUI>();
        if (txtResult == null) Debug.LogError("ERROR: Could not find SelectBttText!");
        
        scoreYou = GameObject.Find("ScoreYou").GetComponent<TextMeshProUGUI>();
        if (scoreYou == null) Debug.LogError("ERROR: Could not find ScoreYou!");
        
        scoreCom = GameObject.Find("ScoreCom").GetComponent<TextMeshProUGUI>();
        if (scoreCom == null) Debug.LogError("ERROR: Could not find ScoreCom!");

        if (choiceSprites == null || choiceSprites.Length == 0)
        {
            Debug.LogError("ERROR: Choice Sprites not assigned!");
        }
        else
        {
            Debug.Log("Game initialized successfully!");
        }

        //init the text before the game start
        if (txtResult != null)
        {
            txtResult.text = "Select the button below";
        }
    }
    void Start()
    {
        // init the game
        InitGame();
        
        // Alternative: Setup button listeners programmatically
        SetupButtonListeners();
    }

    void SetupButtonListeners()
    {
        Button rockBtn = GameObject.Find("Rock Button")?.GetComponent<Button>();
        Button paperBtn = GameObject.Find("Paper Button")?.GetComponent<Button>();
        Button scissorsBtn = GameObject.Find("Scissors Button")?.GetComponent<Button>();

        if (rockBtn != null)
            rockBtn.onClick.AddListener(OnRockButtonClick);
        else
            Debug.LogError("ERROR: Could not find Rock Button!");

        if (paperBtn != null)
            paperBtn.onClick.AddListener(OnPaperButtonClick);
        else
            Debug.LogError("ERROR: Could not find Paper Button!");

        if (scissorsBtn != null)
            scissorsBtn.onClick.AddListener(OnScissorsButtonClick);
        else
            Debug.LogError("ERROR: Could not find Scissors Button!");
    }

    // Update is called once per frame
    void Update()
    {
        //exit if press escape key
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Application.Quit();
        }
    }
    public void OnRockButtonClick()
    {
        CheckResult(1);
    }

    public void OnPaperButtonClick()
    {
        CheckResult(2);
    }

    public void OnScissorsButtonClick()
    {
        CheckResult(3);
    }

    void CheckResult(int yourResult)
    {
        // algorithm determine the result
        // 1 = Rock, 2 = Paper, 3 = Scissors
        // k = you - com
        // If k = 0: draw
        // Else if k = 1 or k = -2: you win
        // Else: pc win

        int comResult = UnityEngine.Random.Range(1, 4);
        int k = yourResult - comResult;
        if (k == 0)
        {
            txtResult.text = "Tie!";
        }
        else if (k == 1 || k == -2)
        {
            cntYou++;
            txtResult.text = "You Win!";
        }
        else
        {
            cntCom++;
            txtResult.text = "Computer Win!";
        }
        SetResult(yourResult, comResult);    // set game result to UI
    }
    void SetResult(int you, int com)
    {
        // change image using the choiceSprites array
        if (choiceSprites != null && choiceSprites.Length >= 3)
        {
            imgYou.sprite = choiceSprites[you - 1];      // 1-3 to 0-2 for array
            imgCom.sprite = choiceSprites[com - 1];      // 1-3 to 0-2 for array

            // invert image com in x axis
            imgCom.transform.localScale = new Vector3(-1, 1, 1);
        }
        
        // Update ScoreYou and ScoreCom display
        if (scoreYou != null)
        {
            scoreYou.text = cntYou.ToString();
        }
        if (scoreCom != null)
        {
            scoreCom.text = cntCom.ToString();
        }
    }
}
