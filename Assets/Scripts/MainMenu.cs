using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using Button = UnityEngine.UI.Button;

public class MainMenu : MonoBehaviour
{
    public GameObject[] characters;
    public int currentSelect;
    private BackGroundMusic _backGroundMusic;
    public GameObject requirement;
    public TextMeshProUGUI requirementText;
    public Button playButton;
    

    public void BackButton()
    {
        _backGroundMusic.PlayButtonSound();
        characters[currentSelect].SetActive(false);
        if (currentSelect == 0)
        {
            currentSelect += 4;
        }
        currentSelect--;
        characters[currentSelect].SetActive(true);
        if (currentSelect * 1000 > _backGroundMusic.score)
        {
            requirement.SetActive(true);
            requirementText.text = currentSelect * 1000 + " POINTS TO UNLOCK";
            playButton.interactable = false;
        }
        else
        {
            requirement.SetActive(false);
            playButton.interactable = true;
        }
    }

    public void NextButton()
    {
        _backGroundMusic.PlayButtonSound();
        characters[currentSelect].SetActive(false);
        if (currentSelect == 3)
        {
            currentSelect -= 4;
        }
        currentSelect++;
        characters[currentSelect].SetActive(true);
        if (currentSelect * 1000 > _backGroundMusic.score)
        {
            requirement.SetActive(true);
            requirementText.text = currentSelect * 1000 + " POINTS TO UNLOCK";
            playButton.interactable = false;
        }
        else
        {
            requirement.SetActive(false);
            playButton.interactable = true;
        }
    }

    public void LoadGamePlay()
    {
        _backGroundMusic.selectIndex = currentSelect;
        SceneManager.LoadScene(1);
    }

    private void Awake()
    {
        _backGroundMusic = GameObject.FindGameObjectWithTag("BackGroundMusic").GetComponent<BackGroundMusic>();
        if (!SaveSystem.IsExists())
        {
            SaveSystem.SaveScore(0.ToString());
        }
        Time.timeScale = 1;
    }
    
    private void Start()
    {
        requirement.SetActive(false);
        currentSelect = 0;
        characters[currentSelect].SetActive(true);
    }
}
