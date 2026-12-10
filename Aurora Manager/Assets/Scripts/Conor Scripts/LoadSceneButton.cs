using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LoadSceneButton : MonoBehaviour
{
    [SerializeField]
    private int SceneIndex = 0;
    [SerializeField]
    private string sceneName;
    private Button button;
    //private TextMeshProUGUI buttonText;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        button = GetComponent<Button>();
        if(button != null )
        {
            button.onClick.AddListener(LoadScene);
        }
    }

    public void LoadScene()
    {
        SceneManager.LoadScene(sceneName);
    }

}
