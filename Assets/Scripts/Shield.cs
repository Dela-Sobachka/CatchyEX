using UnityEngine;

public class Shield : MonoBehaviour
{
    private bool consumed;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!consumed && other.CompareTag("Player"))
        {
            consumed = true;
            GameManager.instance.AddLife(1);

            CartSell cart = other.GetComponent<CartSell>();
            if (cart != null)
            {
                cart.ActivateShield(5f);
            }

            Destroy(gameObject);
        }
    }
}