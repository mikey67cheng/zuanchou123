using UnityEngine;
using TMPro; // Import the TMPro library

public class GameManager : MonoBehaviour
{
    public static GameManager Instance; // 讓 Pocket 找得到

    public TextMeshProUGUI countText; // 分數文字
    public GameObject winTextObject; // You Win 文字物件
    public TextMeshProUGUI messageText; // （選做）母球進洞訊息
    public int totalBalls = 9; // 一般球數量

    private int count; // 分數
    private int ballsIn; // 已進洞的球數（判斷勝利用）

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        count = 0;
        ballsIn = 0;
        SetCountText();
        winTextObject.SetActive(false); // 一開始先隱藏 You Win
        if (messageText != null) messageText.text = "";
    }

    // 一般球進洞：+1 分
    public void BallIn(GameObject ball)
    {
        ball.SetActive(false);
        count = count + 1;
        ballsIn = ballsIn + 1;
        SetCountText();
    }

    // 母球進洞：-1 分，放回球桌（靜止）
    public void CueBallIn(GameObject cueBall)
    {
        cueBall.transform.position = new Vector3(0f, 0.5f, 0f); // 位置 (0, 0.5, 0)
        Rigidbody rb = cueBall.GetComponent<Rigidbody>(); // 取得剛體
        rb.linearVelocity = Vector3.zero; // 移動速度 = 0（Unity 6 可改 linearVelocity）
        rb.angularVelocity = Vector3.zero; // 旋轉速度 = 0

        count = count - 1;
        SetCountText();

        if (messageText != null)
        {
            messageText.text = "Cue ball in! -1";
            CancelInvoke(nameof(ClearMessage));
            Invoke(nameof(ClearMessage), 1.5f);
        }
    }

    void ClearMessage()
    {
        messageText.text = "";
    }

    void SetCountText()
    {
        countText.text = "Count: " + count.ToString();
        if (ballsIn >= totalBalls) // 用進球數判斷，不用分數
        {
            winTextObject.SetActive(true); // Display the win text
        }
    }
}