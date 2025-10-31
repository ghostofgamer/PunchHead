using System.Collections;
using UnityEngine;

public class Bruise : MonoBehaviour
{
    [SerializeField] private float _lifetime = 0.5f;

    private Coroutine _coroutine;

    private void OnEnable()
    {
        if (_coroutine != null)
            StopCoroutine(_coroutine);

        _coroutine = StartCoroutine(FadeAndDestroy());
    }

    private IEnumerator FadeAndDestroy()
    {
        yield return new WaitForSeconds(_lifetime);
        gameObject.SetActive(false);
    }
}