using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using TMPro;

public class StackManager : MonoBehaviour
{
    static bool skipStart;

    [SerializeField] GameObject blockPrefab;
    [SerializeField] Transform baseBlock;
    [SerializeField] TMP_Text scoreText;
    [SerializeField] TMP_Text bestText;
    [SerializeField] GameObject startPanel;
    [SerializeField] GameObject gameOverPanel;
    [SerializeField] TMP_Text finalScoreText;
    [SerializeField] GameObject highScoresPanel;
    [SerializeField] TMP_Text[] scoreLines;
    [SerializeField] float blockHeight = 0.6f;
    [SerializeField] float startSpeed = 5f;
    [SerializeField] float speedIncrease = 0.2f;
    [SerializeField] float perfectTolerance = 0.12f;
    [SerializeField] float cameraOffset = 5f;
    [SerializeField] float cameraSmooth = 5f;

    Transform current;
    Transform top;
    float speed;
    float startOffset;
    float cameraTargetY;
    int score;
    bool started;
    bool gameOver;

    void Start()
    {
        top = baseBlock;
        speed = startSpeed;
        score = 0;
        gameOverPanel.SetActive(false);
        highScoresPanel.SetActive(false);
        UpdateScoreText();
        SpawnBlock();

        started = skipStart;
        startPanel.SetActive(!started);
        skipStart = false;
    }

    void Update()
    {
        if (Pointer.current != null && Pointer.current.press.wasPressedThisFrame)
        {
            if (!started)
            {
                started = true;
                startPanel.SetActive(false);
            }
            else if (!gameOver)
            {
                bool overUI = EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
                if (!overUI) PlaceBlock();
            }
        }

        if (started && !gameOver) MoveBlock();
        FollowCamera();
    }

    void FollowCamera()
    {
        Transform cam = Camera.main.transform;
        float y = Mathf.Lerp(cam.position.y, cameraTargetY, cameraSmooth * Time.deltaTime);
        cam.position = new Vector3(0f, y, cam.position.z);
    }

    void MoveBlock()
    {
        float halfScreen = Camera.main.orthographicSize * Camera.main.aspect;
        float range = Mathf.Max(halfScreen - current.localScale.x / 2f, 0.1f);

        float x = Mathf.Sin((Time.time + startOffset) * speed * 0.5f) * range;
        current.position = new Vector3(x, current.position.y, 0f);
    }

    Color BlockColor(int index)
    {
        float hue = (index * 0.04f) % 1f;
        return Color.HSVToRGB(hue, 0.6f, 1f);
    }

    void SpawnBlock()
    {
        GameObject go = Instantiate(blockPrefab);
        current = go.transform;
        current.localScale = new Vector3(top.localScale.x, blockHeight, 1f);
        current.position = new Vector3(0f, top.position.y + blockHeight, 0f);
        go.GetComponent<SpriteRenderer>().color = BlockColor(score + 1);

        startOffset = Random.value * 6f;
    }

    void UpdateScoreText()
    {
        scoreText.text = score.ToString();
        bestText.text = "Best: " + Mathf.Max(HighScores.Best, score);
    }

    void PlaceBlock()
    {
        float width = top.localScale.x;
        float delta = current.position.x - top.position.x;
        float overlap = width - Mathf.Abs(delta);

        if (overlap <= 0f)
        {
            EndGame();
            return;
        }

        if (Mathf.Abs(delta) <= perfectTolerance)
        {
            current.localScale = new Vector3(width, blockHeight, 1f);
            current.position = new Vector3(top.position.x, current.position.y, 0f);
            score += 2;
        }
        else
        {
            float placedX = top.position.x + delta / 2f;
            current.localScale = new Vector3(overlap, blockHeight, 1f);
            current.position = new Vector3(placedX, current.position.y, 0f);

            GameObject cut = Instantiate(blockPrefab);
            float cutWidth = Mathf.Abs(delta);
            float cutX = placedX + Mathf.Sign(delta) * (overlap / 2f + cutWidth / 2f);
            cut.transform.localScale = new Vector3(cutWidth, blockHeight, 1f);
            cut.transform.position = new Vector3(cutX, current.position.y, 0f);
            cut.GetComponent<SpriteRenderer>().color = current.GetComponent<SpriteRenderer>().color;
            cut.AddComponent<FallingPiece>();

            score += 1;
        }

        UpdateScoreText();

        top = current;
        speed += speedIncrease;
        cameraTargetY = Mathf.Max(0f, top.position.y + cameraOffset);
        SpawnBlock();
    }

    void EndGame()
    {
        gameOver = true;
        current.gameObject.AddComponent<FallingPiece>();

        int rank = HighScores.Add(score);
        finalScoreText.text = rank == 0 ? "NEW BEST: " + score : "Score: " + score;
        UpdateScoreText();
        gameOverPanel.SetActive(true);
    }

    public void Restart()
    {
        skipStart = true;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void ShowScores()
    {
        for (int i = 0; i < scoreLines.Length; i++)
            scoreLines[i].text = (i + 1) + ".  " + HighScores.Get(i);
        highScoresPanel.SetActive(true);
    }

    public void HideScores()
    {
        highScoresPanel.SetActive(false);
    }
}