using UnityEngine;

public class HitVisuals : MonoBehaviour
{
    [Header("Настройка крови")] 
    [SerializeField] private ParticleSystem[] _bloodParticlesPrefabs;

    private int _random;
    
    public void SpawnHitEffect(Vector3 hitPoint, Vector3 normal)
    {
        _random = Random.Range(0, _bloodParticlesPrefabs.Length);
        SpawnBlood(hitPoint, normal, _bloodParticlesPrefabs[_random]);
    }

    private void SpawnBlood(Vector3 hitPoint, Vector3 normal, ParticleSystem bloodPrefab)
    {
        if (bloodPrefab == null) return;

        ParticleSystem ps = Instantiate(bloodPrefab, hitPoint, Quaternion.LookRotation(normal));
        ps.Play();
        Destroy(ps.gameObject, ps.main.duration + ps.main.startLifetime.constantMax);
    }
}