using UnityEngine;

public class CameraBehaviourScript : MonoBehaviour
{
    public GameObject player; // 母球
    public PowerCircle powerCircle; // 力量顯示圈（練習7）

    private Vector3 offset; // 攝影機離母球相對位置
    public float speed = 12.0f; // 母球初速
    public float forceSpd = 9.0f; // 母球蓄力速度
    public float maxForce = 10.0f; // 力量上限（滿圈）
    private float force = 0.0f; // 已經蓄了多少力

    public float distance = 6.0f; // 攝影機離母球距離
    public float xSpeed = 120.0f; // 滑鼠左右移動速度
    public float ySpeed = 120.0f; // 滑鼠上下移動速度
    public float yMinLimit = -20f; // 俯仰角下限
    public float yMaxLimit = 80f; // 俯仰角上限
    public float distanceMin = .5f; // 滾輪距離下限
    public float distanceMax = 15f; // 滾輪距離上限

    private Rigidbody rbody;
    float x = 0.0f;
    float y = 0.0f;

    void Start()
    {
        offset = transform.position - player.transform.position;
        Vector3 angles = transform.eulerAngles;
        x = angles.y;
        y = angles.x;
        rbody = player.GetComponent<Rigidbody>();
    }

    void LateUpdate()
    {
        if (Input.GetMouseButton(0)) // 左鍵按住才有作用
        {
            x += Input.GetAxis("Mouse X") * xSpeed * distance * 0.02f;
            y -= Input.GetAxis("Mouse Y") * ySpeed * 0.02f;
            y = ClampAngle(y, yMinLimit, yMaxLimit);
            Quaternion rotation = Quaternion.Euler(y, x, 0); // 繞 Y 軸轉、繞 X 軸俯仰
            distance = Mathf.Clamp(distance - Input.GetAxis("Mouse ScrollWheel") * 5,
                                   distanceMin, distanceMax);
            Vector3 negDistance = new Vector3(0.0f, 0.0f, -distance);
            offset = rotation * negDistance;
            transform.rotation = rotation;
        }
        transform.position = player.transform.position + offset;

        if (Input.GetMouseButton(1)) // 右鍵按住：蓄力
        {
            force += Time.deltaTime * forceSpd;
            force = Mathf.Min(force, maxForce);
            if (powerCircle != null) powerCircle.SetPower(force, maxForce);
        }
        else if (Input.GetMouseButtonUp(1)) // 右鍵放開：發射
        {
            Vector3 movement = Camera.main.transform.forward;
            movement.y = 0.0f; // 不上下移動
            rbody.AddForce(movement * speed * force, ForceMode.Impulse);
            force = 0.0f;
            if (powerCircle != null) powerCircle.SetPower(0f, maxForce);
        }
    }

    public static float ClampAngle(float angle, float min, float max)
    {
        if (angle < -360F) angle += 360F;
        if (angle > 360F) angle -= 360F;
        return Mathf.Clamp(angle, min, max);
    }
}