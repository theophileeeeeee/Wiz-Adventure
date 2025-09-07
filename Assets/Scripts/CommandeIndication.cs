using UnityEngine;

public class CommandeIndication : MonoBehaviour
{
    public GameObject commandeIndication;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.T))
        {
            if (commandeIndication != null)
            {
                bool isActive = !commandeIndication.activeSelf;
                commandeIndication.SetActive(isActive);
            }
        }
    }
}
