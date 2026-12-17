using UnityEngine;

public class Collector : MonoBehaviour
{
    public int coinValue = 10;

    private bool consumed;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!consumed && other.CompareTag("Player"))
        {
            consumed = true;
            CartSell cart = other.GetComponent<CartSell>();
            if (cart != null)
            {
                cart.AddValue(coinValue);
            }

            Debug.Log("Ящик собран! Цена: " + coinValue);
            Destroy(gameObject);
        }
    }
}