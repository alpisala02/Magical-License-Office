using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    private void Awake()
    {
        if (Instance != null) Destroy(this);
        Instance = this;
    }

    public void ChangeGameState()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void ChangeMenuState()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}
