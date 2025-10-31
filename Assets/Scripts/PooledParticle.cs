using UnityEngine;

public class PooledParticle : MonoBehaviour
{
    [SerializeField] private ParticleSystem _ps;
    [SerializeField] private float _delayDestroy;

    private Coroutine _coroutine;
    private WaitForSeconds _waitForSeconds;

    public ParticleSystem Particle => _ps;

    private void Awake()
    {
        _waitForSeconds = new WaitForSeconds(_delayDestroy);
    }

    public void Play(Vector3 position, Vector3 normal)
    {
        transform.position = position;
        transform.rotation = Quaternion.LookRotation(normal);
        gameObject.SetActive(true);
        _ps.Play();
        float lifetime = _ps.main.duration + _ps.main.startLifetime.constantMax;

        if (_coroutine != null)
            StopCoroutine(_coroutine);

        _coroutine = StartCoroutine(DisableAfter(lifetime));
    }

    private System.Collections.IEnumerator DisableAfter(float delay)
    {
        yield return _waitForSeconds;
        gameObject.SetActive(false);
    }
}