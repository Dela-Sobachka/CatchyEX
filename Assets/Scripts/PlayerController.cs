using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float speed = 10f;
    private float screenHalfWidth;
    private bool secondPlayer;

    void Start()
    {
        screenHalfWidth = Camera.main.orthographicSize * Camera.main.aspect;
        if (secondPlayer) return;

        Vector3 position = transform.position;
        float offset = screenHalfWidth / 3f;
        transform.position = position - Vector3.right * offset;
        GetComponent<SpriteRenderer>().color = new Color(0.18f, 0.45f, 1f);

        PlayerController second = Instantiate(this, position + Vector3.right * offset, transform.rotation);
        second.secondPlayer = true;
        second.GetComponent<SpriteRenderer>().color = new Color(1f, 0.35f, 0.12f);
        second.GetComponent<CartSell>().sellKey = KeyCode.Return;
    }

    void Update()
    {
        if (!GameManager.instance.isPlaying) return;

        KeyCode left = secondPlayer ? KeyCode.LeftArrow : KeyCode.A;
        KeyCode right = secondPlayer ? KeyCode.RightArrow : KeyCode.D;
        float moveInput = (Input.GetKey(right) ? 1 : 0) - (Input.GetKey(left) ? 1 : 0);
        transform.Translate(Vector3.right * moveInput * speed * Time.deltaTime);

        float clampedX = Mathf.Clamp(transform.position.x, -screenHalfWidth, screenHalfWidth);
        transform.position = new Vector3(clampedX, transform.position.y, transform.position.z);
    }
}
