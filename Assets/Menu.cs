using UnityEngine;
using UnityEngine.SceneManagement;

public class Menu : MonoBehaviour
{
    // Pindah Scene
    public void Profil()
    {
        SceneManager.LoadScene("Profile");
    }

    public void CV()
    {
        SceneManager.LoadScene("CV");
    }

    public void Kontak()
    {
        SceneManager.LoadScene("Kontak");
    }

    // Hyperlink Sosial Media
    public void OpenInstagram()
    {
        Application.OpenURL("https://www.instagram.com/yogibastiannn/");
    }

    public void OpenWhatsApp()
    {
        Application.OpenURL("https://wa.me/6281224158753"); 
        // Format WA: wa.me + nomor (tanpa +62)
    }

    public void OpenLinkedIn()
    {
        Application.OpenURL("https://www.linkedin.com/in/yogibastian/");
    }

    public void OpenGithub()
    {
        Application.OpenURL("https://github.com/YogiBastian");
    }
}
