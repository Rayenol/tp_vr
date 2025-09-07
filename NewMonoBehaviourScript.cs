using UnityEngine;

public class QuatriemeScript : MonoBehaviour
{
    public int maxBounces = 10;
    public float bounceForce = 5f;
    private int bounceCount = 0;
    private Rigidbody rb;
    
    private Vector3 initialPosition;
    private Quaternion initialRotation;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        // Sauvegarde de la position et rotation initiales
        initialPosition = transform.position;
        initialRotation = transform.rotation;

        Debug.Log("Je m'appelle " + transform.name);
    }

    private void OnCollisionEnter(Collision collision)
    {
        Debug.Log(collision.transform.name + " est rentré en collision avec moi");

        // Vérifier si on touche le cube
        if (collision.gameObject.name.Equals("cube", System.StringComparison.OrdinalIgnoreCase))
        {
            ResetBall();
        }
        else
        {
            if (bounceCount < maxBounces)
            {
                // Calculer la direction du rebond
                Vector3 bounceDirection = (transform.position - collision.transform.position).normalized;
                rb.AddForce(bounceDirection * bounceForce, ForceMode.Impulse);

                bounceCount++;
                Debug.Log("Bounce " + bounceCount + " on " + collision.transform.name);
            }
            else
            {
                rb.isKinematic = true;
                Debug.Log("Maximum bounces reached. Ball is now kinematic.");
            }
        }
    }

    // Remet la balle à son état initial
    private void ResetBall()
    {
        Debug.Log("Réinitialisation de la balle...");

        rb.linearVelocity = Vector3.zero;  // Supprime toute vitesse
        rb.angularVelocity = Vector3.zero; // Supprime la rotation en mouvement

        transform.position = initialPosition; // Remet à la position initiale
        transform.rotation = initialRotation; // Remet à l'orientation initiale

        bounceCount = 0; // Réinitialise le compteur de rebonds
        rb.isKinematic = false; // Assure que la physique est active

        Debug.Log("Balle réinitialisée !");
    }
}
