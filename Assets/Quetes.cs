using UnityEngine;

public class Quetes : MonoBehaviour
{
    public GameObject quete;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            if (quete != null)
            {
                bool isActive = !quete.activeSelf;
                quete.SetActive(isActive);
            }
        }
    }
}
