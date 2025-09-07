using UnityEngine;

public class CustomButton : MonoBehaviour
{
    public int parentLevel = 3;

    public void CloseTab()
    {
        Transform current = transform;
        for (int i = 0; i < parentLevel; i++)
        {
            if (current.parent != null)
            {
                current = current.parent;
            }
            else
            {
                Debug.LogWarning("Il n'y a pas assez de parents dans la hiérarchie.");
                return;
            }
        }
        Destroy(current.gameObject);
        Time.timeScale = 1;
    }
}