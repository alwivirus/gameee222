using UnityEngine;
using UnityEngine.SceneManagement; // Ini penting untuk urusan pindah scene

public class PindahScene : MonoBehaviour
{
    // Fungsi untuk tombol Play
    public void BukaGame()
    {
        // Angka 1 adalah nomor urut scene game kamu di Build Settings
        SceneManager.LoadScene(1); 
    }

    // Fungsi untuk tombol Exit
    public void KeluarGame()
    {
        Debug.Log("Game Berhenti...");
        Application.Quit(); // Ini hanya berfungsi setelah game di-build (.exe)
    }
}