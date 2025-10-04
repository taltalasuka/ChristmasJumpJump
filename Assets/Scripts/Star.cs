using System.Collections;
using UnityEngine;

public class Star : MonoBehaviour
{
    public MeshRenderer mr;
    public Material spi;
    public Material spiFade;
    private GamePlay _gamePlay;
    public int type;       //0: star         1: coin
    public Vector3 rot;

    private void OnTriggerEnter(Collider other)
    {
        _gamePlay.backGroundMusic.PlayCoinSound();
        _gamePlay.bonus.Play();
        _gamePlay.score += 50;
        Destroy(gameObject);
    }

    private IEnumerator StarAnim(float dur, Vector3 endPos)
    {
        Vector3 startPos = transform.position;
        float elapsed = 0f;
        while (elapsed < dur)
        {
            var t = elapsed / dur;
            transform.position = Vector3.Lerp(startPos, endPos, t);
            yield return null;
            elapsed += Time.deltaTime;
        }
        transform.position = endPos;
    }

    private IEnumerator StarFade(float dur, bool isIn)
    {
        float start;
        float end;
        if (isIn)
        {
            start = 0f;
            end = 1f;
        }
        else
        {
            start = 1f;
            end = 0f;
        }
        float elapsed = 0f;
        while (elapsed < dur)
        {
            var t = elapsed / dur;
            mr.material.color = new Color(mr.material.color.r, mr.material.color.g, mr.material.color.b,
                Mathf.Lerp(start, end, t));
            yield return null;
            elapsed += Time.deltaTime;
        }
        mr.material.color = new Color(mr.material.color.r, mr.material.color.g, mr.material.color.b, end);
    }

    private void Update()
    {
        if (Time.timeScale != 0)
        {
            transform.Rotate(rot.x, rot.y, rot.z, Space.Self);
        }
    }

    private IEnumerator Start()
    {
        if (type == 1)
        {
            _gamePlay = GameObject.FindGameObjectWithTag("GamePlay").GetComponent<GamePlay>();
            mr.material = spiFade;
            StartCoroutine(StarAnim(0.6f, new Vector3(0.4f, 0.04f, 0f)));
            StartCoroutine(StarFade(0.6f, true));
            yield return new WaitForSeconds(0.6f);
            mr.material = spi;
            StartCoroutine(StarAnim(1.8f, new Vector3(-0.2f, 0.04f, 0f)));
            yield return new WaitForSeconds(1.8f);
            mr.material = spiFade;
            StartCoroutine(StarAnim(0.6f, new Vector3(-0.4f, 0f, 0f)));
            StartCoroutine(StarFade(0.6f, false));
            yield return new WaitForSeconds(0.6f);
            Destroy(gameObject);
        }
        else
        {
            _gamePlay = GameObject.FindGameObjectWithTag("GamePlay").GetComponent<GamePlay>();
            mr.material = spiFade;
            StartCoroutine(StarAnim(0.6f, new Vector3(0.4f, 0.15f, 0f)));
            StartCoroutine(StarFade(0.6f, true));
            yield return new WaitForSeconds(0.6f);
            mr.material = spi;
            StartCoroutine(StarAnim(1.8f, new Vector3(-0.2f, 0.15f, 0f)));
            yield return new WaitForSeconds(1.8f);
            mr.material = spiFade;
            StartCoroutine(StarAnim(0.6f, new Vector3(-0.4f, 0.11f, 0f)));
            StartCoroutine(StarFade(0.6f, false));
            yield return new WaitForSeconds(0.6f);
            Destroy(gameObject);
        }
    }
}