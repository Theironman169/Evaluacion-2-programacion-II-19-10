using UnityEngine;

public class Itemplay : MonoBehaviour
{
    private Itemsound itemsnd;

    private void Start()
    {
        itemsnd = GetComponent<Itemsound>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            itemsnd.PlayItemSound();
        }
    }
}
