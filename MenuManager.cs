using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    // Seret objek Panel_Settings ke kotak ini di Inspector
    public GameObject settingsPanel;

    // FUNGSI UNTUK TOMBOL RESUME (MELANJUTKAN)
    public void ResumeGame()
    {
        // 1. Sembunyikan panel settings
        settingsPanel.SetActive(false);
        
        // 2. Kembalikan waktu game menjadi normal
        Time.timeScale = 1f;
        
        Debug.Log("Game Dilanjutkan");
    }

    // FUNGSI UNTUK TOMBOL SETTINGS (PAUSE)
    public void BukaSettings()
    {
        // 1. Munculkan panel settings
        settingsPanel.SetActive(true);
        
        // 2. Hentikan waktu game
        Time.timeScale = 0f;
        
        Debug.Log("Game Di-pause");
    }

    // FUNGSI UNTUK TOMBOL EXIT (KE HALAMAN UTAMA)
    public void KeHalamanUtama()
    {
        // Pastikan waktu kembali normal sebelum pindah scene
        Time.timeScale = 1f;
        
        // Load scene halaman utama (pastikan index 0 di Build Settings)
        SceneManager.LoadScene(0);
    }
}