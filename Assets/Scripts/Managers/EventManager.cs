using UnityEngine;

[RequireComponent (typeof(ServerEvents), typeof(ClientEvents), typeof(InputEvents))]
[RequireComponent (typeof(LoadingEvents), typeof(SettingsEvents), typeof(ActionEvents))]
public class EventManager : MonoBehaviour
{
    public static EventManager Instance { get; private set; }

    public static ServerEvents ServerEvents => Instance._serverEvents;
    public static ClientEvents ClientEvents => Instance._clientEvents;
    public static InputEvents InputEvents => Instance._inputEvents;
    public static LoadingEvents LoadingEvents => Instance._loadingEvents;
    public static SettingsEvents SettingsEvents => Instance._settingsEvents;
    public static ActionEvents ActionEvents => Instance._actionEvents;

    private ServerEvents _serverEvents;
    private ClientEvents _clientEvents;
    private InputEvents _inputEvents;
    private LoadingEvents _loadingEvents;
    private SettingsEvents _settingsEvents;
    private ActionEvents _actionEvents;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);

            _serverEvents = GetComponent<ServerEvents>();
            _clientEvents = GetComponent<ClientEvents>();
            _inputEvents = GetComponent<InputEvents>();
            _loadingEvents = GetComponent<LoadingEvents>();
            _settingsEvents = GetComponent<SettingsEvents>();
            _actionEvents = GetComponent<ActionEvents>();
        }
        else Destroy(gameObject);
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;

            _serverEvents = null;
            _clientEvents = null;
            _inputEvents = null;
            _loadingEvents = null;
            _settingsEvents = null;
            _actionEvents = null;
        }
    }
}
