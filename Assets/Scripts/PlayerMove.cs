using UnityEngine;

public class PlayerMove : MonoBehaviour
{
    public float moveSpeed = 3f;
    public float rotateSpeed = 150f;

    public FloatingJoystick joystick;

    CharacterController controller;

    void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        // キーボード
        float keyMove = Input.GetAxis("Vertical");
        float keyTurn = Input.GetAxis("Horizontal");

        // ジョイスティック
        float joyMove = joystick.Vertical;
        float joyTurn = joystick.Horizontal;

        // 合成
        float move = keyMove + joyMove;
        float turn = keyTurn + joyTurn;

        // 回転
        transform.Rotate(0, turn * rotateSpeed * Time.deltaTime, 0);

        // 前進
        Vector3 forward = transform.forward * move;
        controller.Move(forward * moveSpeed * Time.deltaTime);
    
    Debug.Log(joystick.Horizontal);
    Debug.Log(joystick.Vertical);
    
    }
}
