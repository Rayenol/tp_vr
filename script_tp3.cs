using UnityEngine;

public class BallController : MonoBehaviour
{
    private Vector3 startPosition;
    private bool isDragging = false;
    private Camera mainCamera;
    private GameObject targetGround;

    void Start()
    {
        mainCamera = Camera.main;
        startPosition = transform.position;
    }

    void OnMouseDown()
    {
        isDragging = true;
    }

    void OnMouseDrag()
    {
        if (isDragging)
        {
            Vector3 mousePos = Input.mousePosition;
            mousePos.z = mainCamera.WorldToScreenPoint(transform.position).z;
            transform.position = mainCamera.ScreenToWorldPoint(mousePos);
        }
    }

    void OnMouseUp()
    {
        isDragging = false;
        
        if (targetGround != null)
        {
            transform.position = targetGround.transform.position; // Verrouiller la balle
            GetComponent<Collider>().enabled = false; // Désactiver la collision
        }
        else
        {
            transform.position = startPosition; // Retourner à la position initiale
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("TargetPosition") && other.gameObject.name == gameObject.name + "_Ground")
        {
            targetGround = other.gameObject;
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.gameObject == targetGround)
        {
            targetGround = null;
        }
    }
}
