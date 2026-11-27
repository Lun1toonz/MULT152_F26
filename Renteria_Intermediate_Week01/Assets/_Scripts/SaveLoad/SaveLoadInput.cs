using UnityEngine;
using UnityEngine.InputSystem;

public class SaveLoadInput : MonoBehaviour
{
    [SerializeField]
    private SaveSystem saveSystem;

    public InputActionReference saveAction;
    public InputActionReference loadAction;
    public InputActionReference resetSaveAction;

    void Update()
    {
        if (saveAction.action.triggered)
        {
            Save();
        }

        if (loadAction.action.triggered)
        {
            Load();
        }
        if (resetSaveAction.action.triggered)
        {
            saveSystem.DeleteSave();
        }
    }

    public void Save()
    {
        saveSystem.SaveGame();
    }

    public void Load()
    {
        saveSystem.LoadGame();
    }
    
}
