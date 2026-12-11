using UnityEngine;

public class Pocket : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player")) // 母球
            GameManager.Instance.CueBallIn(other.gameObject);
        else if (other.gameObject.CompareTag("Ball")) // 一般球（用 Pick Up 就改這裡）
            GameManager.Instance.BallIn(other.gameObject);
    }
}
