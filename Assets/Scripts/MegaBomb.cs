using UnityEngine;

public class MegaBomb : MonoBehaviour
{
    private bool consumed;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!consumed && other.CompareTag("Player"))
        {
            consumed = true;
            CartSell cart = other.GetComponent<CartSell>();

            if (cart != null && !cart.isShielded)
            {
                GameManager.instance.LoseLife(2);
                cart.DestroyCargo(1.0f);
                Debug.Log("МЕГА-БОМБА попала! -2 жизни.");
            }
            else
            {
                Debug.Log("Мега-бомба разбилась о щит!");
            }

            Destroy(gameObject);
        }
    }
}