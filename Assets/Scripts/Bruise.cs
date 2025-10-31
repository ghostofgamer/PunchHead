using System.Collections;
using UnityEngine;
using Random = UnityEngine.Random;

public class Bruise : MonoBehaviour
{
    [SerializeField] private float lifetime = 5f;
    [SerializeField] private float _offset = 0.01f;

    private Coroutine _coroutine;
    private WaitForSeconds _waitForSeconds;

    private void Awake()
    {
        _waitForSeconds = new WaitForSeconds(lifetime);
    }

    public void Play(Vector3 position, Vector3 normal)
    {
        transform.position = position + normal * _offset;
        transform.rotation = Quaternion.LookRotation(normal);
        transform.Rotate(Vector3.forward, Random.Range(0f, 360f));
        gameObject.SetActive(true);

        if (_coroutine != null)
            StopCoroutine(_coroutine);

        _coroutine = StartCoroutine(FadeAndDisable());
    }

    private IEnumerator FadeAndDisable()
    {
        yield return _waitForSeconds;
        gameObject.SetActive(false);
    }
}