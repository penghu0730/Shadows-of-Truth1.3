using System.Collections.Generic;
using UnityEngine;

public class TeamManager : MonoBehaviour
{
    public static TeamManager Instance;

    [Header("Team Setup")]
    public List<GameObject> playerTeamPrefabs = new List<GameObject>();
    public int maxTeamSize = 5; 
    private const string SaveTeamMember ="SavedTeam";

   
    private void Awake()
    {
        SetupSingleton();
        LoadTeam();
    }

    private void Update()
    {
        if(Input.GetKeyDown(KeyCode.Space))
        {
            DeleteSavedTeam();
        }
    }

    private void SetupSingleton()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); 
        }
        else
        {
            Destroy(gameObject); 
        }
    }

    private bool CanAddToTeam()
    {
        return playerTeamPrefabs.Count < maxTeamSize;
    }

    public bool AddToTeam(GameObject characterPrefab)
    {
        if (CanAddToTeam())
        {
            playerTeamPrefabs.Add(characterPrefab);
            SaveTeam();
            return true;
        }
        return false;
    }
   

    public void RemoveFromTeam(GameObject characterPrefab)
    {
        playerTeamPrefabs.Remove(characterPrefab);
        SaveTeam();
    }

    public void SaveTeam()
    {
        List<string> prefabNames = GetPrefabNames();
        string json = JsonUtility.ToJson(new SaveData { names = prefabNames });
        PlayerPrefs.SetString(SaveTeamMember, json);
        PlayerPrefs.Save();
    }

    public void LoadTeam()
    {
        if (PlayerPrefs.HasKey(SaveTeamMember))
        {
            string json = PlayerPrefs.GetString(SaveTeamMember);
            SaveData data = JsonUtility.FromJson<SaveData>(json);
            RestoreTeam(data);
        }
    }

    private void RestoreTeam(SaveData data)
    {
        playerTeamPrefabs.Clear();
        foreach (string name in data.names)
        {
            GameObject loadedPrefab = Resources.Load<GameObject>("Characters/" + name);
            if (loadedPrefab != null)
            {
                playerTeamPrefabs.Add(loadedPrefab);
            }
            else
            {
                Debug.LogWarning("Could not load prefab: " + name);
            }
        }
    }


    private List<string> GetPrefabNames()
    {
        List<string> prefabNames = new List<string>();
        foreach (GameObject prefab in playerTeamPrefabs)
        {
            prefabNames.Add(prefab.name);
        }
        return prefabNames;
    }

    private void DeleteSavedTeam()
    {
        PlayerPrefs.DeleteKey(SaveTeamMember);
    }


    [System.Serializable]
    private class SaveData
    {
        public List<string> names;
    }


}

