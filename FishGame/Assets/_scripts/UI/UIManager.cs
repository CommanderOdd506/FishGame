using System.Collections.Generic;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    public MonoBehaviour[] Screens;

    Dictionary<ScreenID, IScreen> _screens;

    IScreen _activeScreen;

    void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
        }
        Instance = this;

        BuildScreenDictionary();
    }

    void BuildScreenDictionary()
    {
        _screens = new Dictionary<ScreenID, IScreen>();
        foreach (var screen in Screens)
        {
            IScreen screenScript = (IScreen)screen;
            if (screenScript != null && !_screens.ContainsKey(screenScript.ScreenID))
            { 
                _screens.Add(screenScript.ScreenID, screenScript);
            }
        }
    }

    public void ShowScreen(int screenInt)
    {
        ScreenID screenID = (ScreenID)screenInt;
        ShowScreen(screenID);
    }
    public void ShowScreen(ScreenID screenID)
    {

        if (screenID != null && !_screens.ContainsKey(screenID)) return;

        HideScreen();

        IScreen screen = _screens[screenID];
        if (screen != null)
        {
            screen.OnShow();
            _activeScreen = screen;
        }
    }

    public void HideScreen()
    {
        if (_activeScreen != null)
        {
            _activeScreen.OnHide();
        }

    }
    public void ReturnToDock()
    {
        Debug.Log("Returning to Dock menu");
        UIManager.Instance.ShowScreen(ScreenID.Dock);
    }

}
