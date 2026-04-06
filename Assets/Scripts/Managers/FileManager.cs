using System.IO;
using System.Threading.Tasks;
using UnityEngine;

public class FileManager : MonoBehaviour
{
    public static FileManager Instance { get; private set; }

    [SerializeField] private GameObject _fileSyncerObject;

    private IFileSyncer _fileSyncer = null;

    public static async Task<T> ReadFileAsync<T>(string fileName, bool createFile = false)
        where T : class, new()
    {
        if (Instance == null) { Debug.LogError($"(FileManager) Tried to read before FileManager was initialized."); return null; }
        if (string.IsNullOrEmpty(fileName)) { Debug.LogError($"(FileManager) Cannot read from an empty file name."); return null; }

        if (Instance._fileSyncer != null) await Instance._fileSyncer.PullAsync(fileName);

        if (!FileExists(fileName))
        {
            if (!createFile)
            {
                Debug.LogError($"(FileManager) File with name {fileName} does not exist.");
                return null;
            }
            else
            {
                Debug.LogWarning($"(FileManager) Creating a new file to read from...");
                await WriteFileAsync(fileName, new T());
            }
        }

        string path = GetFullPath(fileName);

        return JsonUtility.FromJson<T>(await File.ReadAllTextAsync(path));
    }

    public static async Task WriteFileAsync<T>(string fileName, T obj)
        where T : class
    {
        if (Instance == null) { Debug.LogError($"(FileManager) Tried to write before FileManager was initialized."); return; }
        if (string.IsNullOrEmpty(fileName)) { Debug.LogError($"(FileManager) Cannot write to an empty file name."); return; }
        
        string path = GetFullPath(fileName);
        
        await File.WriteAllTextAsync(path, JsonUtility.ToJson(obj));

        if (Instance._fileSyncer != null) await Instance._fileSyncer.PushAsync(path);
    }

    public static bool FileExists(string fileName) => File.Exists(GetFullPath(fileName));

    private static string GetFullPath(string fileName) => Application.persistentDataPath + fileName;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);

            if (_fileSyncerObject == null) return;

            if (_fileSyncerObject.TryGetComponent(out IFileSyncer fileSyncer)) _fileSyncer = fileSyncer;
            else Debug.LogError($"(FileManager) The provided File Syncer Object {_fileSyncerObject.name} does not have a component that implements {typeof(IFileSyncer)}");
        }
        else Destroy(gameObject);
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }
}
