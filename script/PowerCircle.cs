using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PowerCircle : MonoBehaviour
{
    public Image fillImage; // 拖入 Fill
    public TextMeshProUGUI percentText; // 拖入 PercentText
    public Color lowColor = Color.green; // 力量小的顏色
    public Color highColor = Color.red; // 力量大的顏色

    public float power = 0f; // 方法1：用 public 變數傳力量
    public float maxPower = 10f; // 力量上限（滿圈）

    private CanvasGroup group;

    void Awake()
    {
        group = GetComponent<CanvasGroup>();
    }

    // 方法2：用 public 副程式的參數傳力量
    public void SetPower(float value, float max)
    {
        power = value;
        maxPower = max;
    }

    void Update()
    {
        float ratio = Mathf.Clamp01(power / maxPower); // 0 ~ 1
        fillImage.fillAmount = ratio; // 圈填多少
        fillImage.color = Color.Lerp(lowColor, highColor, ratio); // 綠 → 紅

        if (percentText != null)
            percentText.text = Mathf.RoundToInt(ratio * 100) + "%";

        // 沒蓄力就隱藏（用 alpha，不用 SetActive，否則 Update 會停掉）
        if (group != null)
            group.alpha = power > 0f ? 1f : 0f;
    }
}