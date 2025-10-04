using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Object = UnityEngine.Object;
using Random = UnityEngine.Random;

public class GamePlay : MonoBehaviour
{
    public Object brick;
    private float _brickTimeCounter;
    public Object spike;
    private float _spikeTimeCounter;
    public Object star;
    public Object poison;
    public Object box;
    public Object coin;
    public Object[] player;
    public int playerChoice;
    private Object _p;
    public int score;
    public int highScore;
    private float _scoreTimeCounter;
    public bool isDead;
    public GameObject pausePanel;
    public GameObject losePanel;
    public bool isDisabled;
    public EventSystem eventSystem;
    public bool isOverPauseButton;
    private PointerEventData _pointerEventData;
    public GraphicRaycaster rayCaster;
    public TextMeshProUGUI scoreText;
    private bool _hasCalled;
    public BackGroundMusic backGroundMusic;
    public TextMeshProUGUI scoreLoseText;
    public TextMeshProUGUI highScoreLoseText;
    public Sprite[] musicSprite;         //0: music          1: mute
    public Image musicImage;
    public Image loseMusicImage;
    public ParticleSystem bonus;
    

    private void CreateOb(Object ob, Vector3 pos, Vector3 rot)
    {
        Object temp = Instantiate(ob, pos, Quaternion.Euler(rot));
        temp.GetComponent<Transform>().parent = transform;
    }

    private IEnumerator CreatePlayer()
    {
        yield return new WaitForSeconds(2f);
        Object temp = Instantiate(player[playerChoice], new Vector3(-0.1f, 0.3f, 0f), Quaternion.Euler(Vector3.up * 90));
        temp.GetComponent<Transform>().parent = transform;
        _p = temp;
    }

    private void ModifyIsOverPauseBut()
    {
        _pointerEventData = new PointerEventData(eventSystem);
        _pointerEventData.position = Input.mousePosition;
        List<RaycastResult> results = new List<RaycastResult>();
        rayCaster.Raycast(_pointerEventData, results);
        bool t = false;
        foreach (RaycastResult result in results)
        {
            if (result.gameObject.CompareTag("Pause"))
            {
                t = true;
            }
        }
        isOverPauseButton = t;
    }

    private void ModifyScore()
    {
        _scoreTimeCounter += Time.deltaTime;
        if (_scoreTimeCounter >= 0.3f)
        {
            score += 1;
            _scoreTimeCounter = 0;
        }
        if (score > highScore)
        {
            highScore = score;
        }
    }

    public void PauseBut()
    {
        backGroundMusic.PlayButtonSound();
        Time.timeScale = 0;
        isDisabled = true;
        pausePanel.SetActive(true);
    }

    public void ResumeBut()
    {
        backGroundMusic.PlayButtonSound();
        Time.timeScale = 1;
        isDisabled = false;
        pausePanel.SetActive(false);
    }

    public void HomeBut()
    {
        backGroundMusic.PlayButtonSound();
        SceneManager.LoadScene(0);
    }

    public void MusicToggle()
    {
        if (backGroundMusic.isMute)
        {
            backGroundMusic.isMute = false;
            backGroundMusic.backgroundMusic.mute = false;
            musicImage.sprite = musicSprite[0];
            loseMusicImage.sprite = musicSprite[0];
            backGroundMusic.PlayButtonSound();
        }
        else
        {
            backGroundMusic.isMute = true;
            backGroundMusic.backgroundMusic.mute = true;
            musicImage.sprite = musicSprite[1];
            loseMusicImage.sprite = musicSprite[1];
        }
    }

    private IEnumerator LoseAnim()
    {
        if (!_hasCalled)
        {
            yield return new WaitForSeconds(2f);
            StopAllCoroutines();
            backGroundMusic.PlayLoseSound();
            losePanel.SetActive(true);
            _hasCalled = true;
            scoreLoseText.text = "SCORE: " + score;
            highScoreLoseText.text = "HIGH SCORE: " + highScore;
        }
    }
    
    public void Replay()
    {
        backGroundMusic.PlayButtonSound();
        foreach (Transform child in transform)
        {
            Destroy(child.GetComponent<GameObject>());
        }
        isDead = false;
        isDisabled = false;
        _hasCalled = false;
        score = 0;
        _brickTimeCounter = 0;
        _spikeTimeCounter = -2f;
        StartCoroutine(CreatePlayer());
        losePanel.SetActive(false);
    }
    
    private void Start()
    {
        pausePanel.SetActive(false);
        losePanel.SetActive(false);
        Time.timeScale = 1;
        StartCoroutine(CreatePlayer());
        backGroundMusic = GameObject.FindGameObjectWithTag("BackGroundMusic").GetComponent<BackGroundMusic>();
        backGroundMusic.PlayButtonSound();
        playerChoice = backGroundMusic.selectIndex;
        if (highScore < backGroundMusic.score)
        {
            highScore = backGroundMusic.score;
        }
        musicImage.sprite = musicSprite[backGroundMusic.isMute ? 1 : 0];
        loseMusicImage.sprite = musicSprite[backGroundMusic.isMute ? 1 : 0];
        _spikeTimeCounter = -2f;
    }

    private void Update()
    {
        if (!isDead)
        {
            if (_brickTimeCounter >= 0.28f)
            {
                if (_spikeTimeCounter >= 1.12f)
                {
                    int ty;
                    ty = Random.Range(0, 3);
                    if (ty == 0)
                    {
                        CreateOb(spike, new Vector3(0.6f, -0.025f, 0f),Vector3.zero);
                    }
                    else if(ty == 1)
                    {
                        CreateOb(poison, new Vector3(0.6f, -0.03f, 0f), Vector3.zero);
                    }
                    else
                    {
                        CreateOb(box, new Vector3(0.6f,0.145f, 0f), Vector3.zero);
                    }

                    int temp;
                    temp = Random.Range(0, 4);
                    if (temp == 1)
                    {
                        if (ty != 2)
                        {
                            CreateOb(star, new Vector3(0.6f, 0.11f, 0f), new Vector3(90f,90f,0f));
                        }
                        else
                        {
                            CreateOb(coin, new Vector3(0.6f, 0f, 0f), Vector3.forward * 90);
                        }
                    }
                    _spikeTimeCounter = 0f;
                }
                CreateOb(brick,new Vector3(0.6f, -0.04f, 0f), Vector3.zero);
                _brickTimeCounter = 0f;
            }
            _brickTimeCounter += Time.deltaTime;
            _spikeTimeCounter += Time.deltaTime;
            ModifyIsOverPauseBut();
            ModifyScore();
            scoreText.text = "SCORE: " + score;
        }
        else
        {
            Destroy(_p);
            if (highScore > backGroundMusic.score)
            {
                backGroundMusic.score = highScore;
                SaveSystem.SaveScore(highScore.ToString());
            }
            StartCoroutine(LoseAnim());
        }
    }
}
