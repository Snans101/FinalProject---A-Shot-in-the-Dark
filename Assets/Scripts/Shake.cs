using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class Shake : MonoBehaviour
{
    public string stringpos;
    public bool start = false;
    public AnimationCurve curve;
    public float duration = 0.1f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (start)
        {
            start = false;
            StartCoroutine(shake());
        }
    }
    public IEnumerator shake()
    {
        Vector3 startPosition = new(0f, 0f, -10f);
        stringpos = startPosition.ToString();
        Debug.Log(stringpos);
        float elapsedTime = 0f;
        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;
            float strength = curve.Evaluate(elapsedTime / duration);
            transform.localPosition = startPosition + Random.insideUnitSphere * strength;
            yield return null;
        }
        transform.localPosition = startPosition;

    }
}
