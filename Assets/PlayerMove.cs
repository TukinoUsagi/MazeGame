using UnityEngine;

public class PlayerMove : MonoBehaviour
{
    CharacterController controller;
    float speed = 5f;

    void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        Vector3 move = new Vector3(h, 0, v);

        controller.Move(move * speed * Time.deltaTime);
    }
}
