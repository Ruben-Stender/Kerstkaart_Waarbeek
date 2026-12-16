using UnityEngine;
using UnityEngine.SceneManagement;

public class Button_Scripts : MonoBehaviour
{
    public GameObject wbWrapped;

    public void OnWrapped()
    {
        wbWrapped.SetActive(!wbWrapped.activeSelf);
    }

    public void OnSim()
    {
        SceneManager.LoadScene("IngmarJiggleScene");
    }
}
