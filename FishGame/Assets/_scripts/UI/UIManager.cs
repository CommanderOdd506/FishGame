using System.Collections.Generic;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    public MonoBehaviour[] Screens;

    [Header("Audio")]
    public BoatEngineAudio boatEngineAudio;
    public bool HasOpenScreen => _activeScreen != null;
    Dictionary<ScreenID, IScreen> _screens;

    IScreen _activeScreen;

    List<ScreenID> _screenHistory = new List<ScreenID>();

    bool dontPlayOpenAudio;

    void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        BuildScreenDictionary();
    }

    void BuildScreenDictionary()
    {
        _screens = new Dictionary<ScreenID, IScreen>();
        foreach (var screen in Screens)
        {
            IScreen screenScript = screen as IScreen;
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
        ShowScreen(screenID, true);
    }

    void ShowScreen(ScreenID screenID, bool addToHistory)
    {
        if (!dontPlayOpenAudio)
        {
            AudioManager.instance.PlayOneShot(3);
        }
        dontPlayOpenAudio = false;

        if (!_screens.ContainsKey(screenID)) return;

        HideScreen();

        IScreen screen = _screens[screenID];
        if (screen != null)
        {
            screen.OnShow();
            _activeScreen = screen;

            // don't push duplicates of the current top
            if (addToHistory && (_screenHistory.Count == 0 || _screenHistory[_screenHistory.Count - 1] != screenID))
            {
                _screenHistory.Add(screenID);
            }
        }

        UpdateEngineAudio();
    }


    public void HideScreen()
    {
        if (_activeScreen != null)
        {
            _activeScreen.OnHide();
            _activeScreen = null;
        }

        UpdateEngineAudio();
    }

    public void CloseAllScreens()
    {
        HideScreen();
        _screenHistory.Clear();
    }
    public void GoBack()
    {
        if (_screenHistory.Count > 1)
        {
            dontPlayOpenAudio = true;
            _screenHistory.RemoveAt(_screenHistory.Count - 1);
            ShowScreen(_screenHistory[_screenHistory.Count - 1], false);
        }
        else
        {
            CloseAllScreens();
        }
    }
    public void ReturnToDock()
    {
        Debug.Log("Returning to Dock menu");
        UIManager.Instance.ShowScreen(ScreenID.Dock);
    }

    public bool IsLastScreen()
    {
        return _screenHistory.Count <= 1;
    }

    // any screen open = engine muted, no screen open = engine on
    void UpdateEngineAudio()
    {
        if (boatEngineAudio == null) return;

        bool isAnyScreenOpen = _activeScreen != null;
        boatEngineAudio.SetEngineAudioEnabled(!isAnyScreenOpen);
    }
}