using System;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Scriptable object for debug settings during development. Edit settings using the
/// Debug Settings asset under Debug/Resources.
/// </summary>

[CreateAssetMenu(fileName = "Debug Settings", menuName = "Debug/Debug Settings")]
public class DebugSettings : ScriptableObject
{
    private static DebugSettings _instance;
    public static DebugSettings Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = Resources.Load<DebugSettings>("Debug Settings");
            }

            return _instance;
        }
    }

#if UNITY_EDITOR
    public const bool IsEditor = true;
#else
    public const bool IsEditor = false;
#endif

    #region Settings

    [SerializeField, Tooltip("Enables or disables all debug settings.")]
    private bool enableDebugMode;
    public bool EnableDebugMode => (enableDebugMode && IsEditor);

    [Header("Player Debug Settings")]

    [SerializeField, Tooltip("Player will not take damage when this is enabled.")]
    private bool enablePlayerInvincibility;
    [SerializeField, Tooltip("Player will not die, but can still be damaged, when this is enabled.")]
    private bool disablePlayerDeath;

    public bool EnablePlayerInvincibility => (enablePlayerInvincibility && EnableDebugMode);
    public bool DisablePlayerDeath => (disablePlayerDeath && EnableDebugMode);

    #endregion


    #region Inputs
    [Header("Input Debug Settings")]

    [SerializeField] private InputActionAsset inputActions;
    [SerializeField, Tooltip("Enables or disables debug input actions.")]
    private bool enableDebugInputs;
    public bool EnableDebugInputs => (enableDebugInputs && EnableDebugMode);

    private InputActionMap debugMap;

    private InputAction killPlayer1Action;
    private InputAction killPlayer2Action;

    public event Action OnKillPlayer1;
    public event Action OnKillPlayer2;

#if UNITY_EDITOR
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void InitializeInput()
    {
        if (Instance != null)
        {
            Instance.EnableInputs();
        }
    }
#endif

    private void EnableInputs()
    {
        if (!EnableDebugInputs)
        {
            return;
        }
        debugMap = inputActions.FindActionMap("Debug", true);

        killPlayer1Action = debugMap.FindAction("KillPlayer1", true);
        killPlayer2Action = debugMap.FindAction("KillPlayer2", true);

        killPlayer1Action.performed += OnKillPlayer1Performed;
        killPlayer2Action.performed += OnKillPlayer2Performed;

        debugMap.Enable();
    }

    private void OnDisable()
    {
        if (killPlayer1Action != null)
        {
            killPlayer1Action.performed -= OnKillPlayer1Performed;
        }
        if (killPlayer2Action != null)
        {
            killPlayer2Action.performed -= OnKillPlayer2Performed;
        }   

        debugMap.Disable();
    }

    private void OnKillPlayer1Performed(InputAction.CallbackContext context) => OnKillPlayer1?.Invoke();
    private void OnKillPlayer2Performed(InputAction.CallbackContext context) => OnKillPlayer2?.Invoke();

#endregion
}
