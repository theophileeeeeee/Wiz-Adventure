using UnityEngine;

public class BoxTUTO : MonoBehaviour
{
    public GameObject tutoBox;
    void Start()
    {
        tutoBox.SetActive(false);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && PlayerPrefs.GetInt("FlameUnlocked", 0) != 1)
        {
            tutoBox.SetActive(true);
        }
    }
    void Update()
    {
        if (Input.GetMouseButtonDown(1))
        {
            tutoBox.SetActive(false);
        }
    }
}
