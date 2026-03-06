using UnityEngine;

public class PlayerMove : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float rotateSpeed = 120f;

    public Joystick joystick;

    CharacterController controller;

    void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        float move = Input.GetAxis("Vertical");     // 前後
        float turn = Input.GetAxis("Horizontal");   // 左右

        // プレイヤー回転
        transform.Rotate(0, turn * rotateSpeed * Time.deltaTime, 0);

        // 前方向へ移動
        Vector3 forward = transform.forward * move;

        controller.Move(forward * moveSpeed * Time.deltaTime);
    }
}
