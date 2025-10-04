using System.Collections;
using UnityEngine;

public class Spike : MonoBehaviour
{
    public MeshRenderer mr;
    public Material spi;
    public Material spiFade;
    private GamePlay _gamePlay;
    public int type;  //0: spike         1: poison        2: box

    private void OnTriggerEnter(Collider other)
    {
        _gamePlay.backGroundMusic.PlayHitSound();
        _gamePlay.isDead = true;
    }

    private IEnumerator SpikeAnim(float dur, Vector3 endPos)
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

    private IEnumerator SpikeFade(float dur, bool isIn)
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

    private IEnumerator Start()
    {
        _gamePlay = GameObject.FindGameObjectWithTag("GamePlay").GetComponent<GamePlay>();
        if (type == 0)
        {
            mr.material = spiFade;
            StartCoroutine(SpikeAnim(0.6f, new Vector3(0.4f, 0.015f, 0f)));
            StartCoroutine(SpikeFade(0.6f, true));
            yield return new WaitForSeconds(0.6f);
            mr.material = spi;
            StartCoroutine(SpikeAnim(1.8f, new Vector3(-0.2f, 0.015f, 0f)));
            yield return new WaitForSeconds(1.8f);
            mr.material = spiFade;
            StartCoroutine(SpikeAnim(0.6f, new Vector3(-0.4f, -0.025f, 0f)));
            StartCoroutine(SpikeFade(0.6f, false));
            yield return new WaitForSeconds(0.6f);
        }
        else if(type == 1)
        {
            mr.material = spiFade;
            StartCoroutine(SpikeAnim(0.6f, new Vector3(0.4f, 0.01f, 0f)));
            StartCoroutine(SpikeFade(0.6f, true));
            yield return new WaitForSeconds(0.6f);
            mr.material = spi;
            StartCoroutine(SpikeAnim(1.8f, new Vector3(-0.2f, 0.01f, 0f)));
            yield return new WaitForSeconds(1.8f);
            mr.material = spiFade;
            StartCoroutine(SpikeAnim(0.6f, new Vector3(-0.4f, -0.03f, 0f)));
            StartCoroutine(SpikeFade(0.6f, false));
            yield return new WaitForSeconds(0.6f);
        }
        else
        {
            mr.material = spiFade;
            StartCoroutine(SpikeAnim(0.6f, new Vector3(0.4f, 0.185f, 0f)));
            StartCoroutine(SpikeFade(0.6f, true));
            yield return new WaitForSeconds(0.6f);
            mr.material = spi;
            StartCoroutine(SpikeAnim(1.8f, new Vector3(-0.2f, 0.185f, 0f)));
            yield return new WaitForSeconds(1.8f);
            mr.material = spiFade;
            StartCoroutine(SpikeAnim(0.6f, new Vector3(-0.4f, 0.145f, 0f)));
            StartCoroutine(SpikeFade(0.6f, false));
            yield return new WaitForSeconds(0.6f);
        }
        Destroy(gameObject);
    }
}