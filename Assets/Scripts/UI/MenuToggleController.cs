using UnityEngine;

public class MenuToggleController : MonoBehaviour
{
    public GameObject menuPanel;
    public GameObject codecPanel;
    public KeyCode toggleKey = KeyCode.Tab;

    void Update()
    {
        if (menuPanel == null) return;

        if (Input.GetKeyDown(toggleKey))
        {
            if (codecPanel != null && codecPanel.activeSelf) return;

            bool nextState = !menuPanel.activeSelf;
            menuPanel.SetActive(nextState);

            Cursor.lockState = nextState ? CursorLockMode.None : CursorLockMode.Locked;
            Cursor.visible = nextState;
            Time.timeScale = nextState ? 0f : 1f;
        }
    }
}