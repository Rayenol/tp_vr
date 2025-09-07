using UnityEngine;

public class Premier_script : MonoBehaviour
{
    private int i;

    // Start is called before the first frame update
    void Start()
    {
        Debug.Log("Hello World");
        i = 0;
    }

    // Update is called once per frame
    void Update()
    {
        i++;
        Debug.Log("Je boucle " + i.ToString() + " fois.");
    }
}
