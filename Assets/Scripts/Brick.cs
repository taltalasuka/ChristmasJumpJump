using System.Collections;
using UnityEngine;

public class Brick : MonoBehaviour
{
    public MeshRenderer mr;

    private IEnumerator BrickAnim(float dur, Vector3 endPos)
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

    private IEnumerator BrickFade(float dur, bool isIn)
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
        StartCoroutine(BrickAnim(0.6f, new Vector3(0.4f, 0f, 0f)));
        StartCoroutine(BrickFade(0.6f, true));
        yield return new WaitForSeconds(0.6f);
        StartCoroutine(BrickAnim(1.8f, new Vector3(-0.2f, 0f, 0f)));
        yield return new WaitForSeconds(1.8f);
        StartCoroutine(BrickAnim(0.6f, new Vector3(-0.4f, -0.04f, 0f)));
        StartCoroutine(BrickFade(0.6f, false));
        yield return new WaitForSeconds(0.6f);
        Destroy(gameObject);
    }
}
