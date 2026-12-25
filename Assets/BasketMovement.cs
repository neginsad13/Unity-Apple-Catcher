using UnityEngine;

public class BasketMovement : MonoBehaviour
{
    public float speed = 8f;

    void Update()
    {
        float move = Input.GetAxisRaw("Horizontal");
        Vector3 pos = transform.position;
        pos.x += move * speed * Time.deltaTime;
        pos.x = Mathf.Clamp(pos.x, -7f, 7f);
        transform.position = pos;
    }
}
