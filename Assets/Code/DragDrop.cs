using UnityEngine;

public class DragDrop : MonoBehaviour
{
    private bool isDragging = false;

    private bool isplaced = false;
    private Vector3 offset;

    void Update()
    {
        if (isDragging && !isplaced)
        {
            transform.position = Camera.main.ScreenToWorldPoint(Input.mousePosition) + offset;
        }
    }

    void OnMouseDown()
    {
        offset = transform.position - Camera.main.ScreenToWorldPoint(Input.mousePosition);
        isDragging = true;
    }

    void OnMouseUp()
    {
        isDragging = false;
        isplaced = true;
        
    }
}
