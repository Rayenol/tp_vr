using UnityEngine;

public class TroisiemeScript : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        Debug.Log("Je m'appelle " + this.transform.name);
    }

  private void OnTriggerEnter(Collider other)
    {
        Rigidbody rb = GetComponent<Rigidbody>();
        Debug.Log(other.transform.name + " est rentré en collision avec moi !");
        rb.isKinematic = true;
    }

}
