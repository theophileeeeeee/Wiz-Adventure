using UnityEngine;

public class FadeSystemManager : MonoBehaviour
{
    public static FadeSystemManager Instance { get; private set; }
    public Animator fadeSystem;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
}