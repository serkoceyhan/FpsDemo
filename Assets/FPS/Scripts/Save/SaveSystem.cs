using UnityEngine;
using UnityEngine.SceneManagement;

public static class SaveSystem
{
    const string lastSceneKey = "LastSceneName";

    // Aktif sahneyi kaydet
    public static void SaveCurrentScene()
    {
        string sceneName = SceneManager.GetActiveScene().name;
        PlayerPrefs.SetString(lastSceneKey, sceneName);
        PlayerPrefs.Save();
    }

    // Kayıtlı sahneyi al
    public static string GetSavedScene()
    {
        return PlayerPrefs.GetString(lastSceneKey, "");
    }

    // Kayıtlı sahneyi yükle
    public static void LoadSavedScene()
    {
        string scene = GetSavedScene();
        if (!string.IsNullOrEmpty(scene))
            SceneManager.LoadScene(scene);
        else
            Debug.LogWarning("Kayıtlı sahne bulunamadı!");
    }

    // Kaydı temizle (opsiyonel, Yeni Oyun için)
    public static void ClearSave()
    {
        PlayerPrefs.DeleteKey(lastSceneKey);
    }
}