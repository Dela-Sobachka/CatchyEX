using UnityEngine;

public class Bomb : MonoBehaviour
{
    public int livesToRemove = 1;

    private bool consumed;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!consumed && other.CompareTag("Player"))
        {
            consumed = true;
            CartSell cart = other.GetComponent<CartSell>();

            if (cart != null && !cart.isShielded)
            {
                GameManager.instance.LoseLife(livesToRemove);
                cart.DestroyCargo(0.1f);
                Debug.Log("Бомба попала! -1 жизнь.");
            }
            else
            {
                Debug.Log("Бомба разбилась о щит!");
            }

            Destroy(gameObject);
        }
    }
}