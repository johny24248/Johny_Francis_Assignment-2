using UnityEngine;

public class DropScript : MonoBehaviour
{
    [SerializeField] private GameObject itemsToDrop;
    [SerializeField] private Transform dropPoint;

    public void DropItem()
    {
        if (itemsToDrop == null || dropPoint == null)
            return;

        Instantiate(
            itemsToDrop,
            dropPoint.position,
            dropPoint.rotation
        );
    }

    public void HideButton()
    {
        Destroy(gameObject);
    }
}