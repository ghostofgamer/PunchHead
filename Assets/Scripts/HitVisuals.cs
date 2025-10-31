using System.Collections.Generic;
using SpawnContent;
using UnityEngine;

public class HitVisuals : MonoBehaviour
{
    [Header("Синяки")]
    [SerializeField] private GameObject[] _bruisePrefabs;
    [SerializeField] private Transform _headMesh;
    [SerializeField] private int _bruisePoolSize = 10;

    [Header("Настройка крови")]
    [SerializeField] private PooledParticle[] _bloodPrefabs;
    [SerializeField] private Transform _poolContainer;
    [SerializeField] private int _poolSize = 10;

    private List<ObjectPool<PooledParticle>> _bloodPools;
    private List<ObjectPool<Bruise>> _bruisePools;
    private int _indexRandom;

    private void Awake()
    {
        _bloodPools = new List<ObjectPool<PooledParticle>>();
        
        foreach (var prefab in _bloodPrefabs)
        {
            var pool = new ObjectPool<PooledParticle>(prefab, _poolSize, _poolContainer);
            _bloodPools.Add(pool);
        }
        
        _bruisePools = new List<ObjectPool<Bruise>>();
        
        foreach (var prefab in _bruisePrefabs)
        {
            var pool = new ObjectPool<Bruise>(prefab.GetComponent<Bruise>(), _bruisePoolSize, _headMesh);
            _bruisePools.Add(pool);
        }
    }

    public void SpawnHitEffect(Vector3 hitPoint, Vector3 normal)
    {
        if (_bloodPools.Count > 0)
        {
            _indexRandom = Random.Range(0, _bloodPools.Count);
            var pool = _bloodPools[_indexRandom];
            
            if (pool.TryGetObject(out PooledParticle particle, _bloodPrefabs[_indexRandom]))
                particle.Play(hitPoint, normal);
        }
        
        if (_bruisePools.Count > 0)
        {
            _indexRandom = Random.Range(0, _bruisePools.Count);
            var pool = _bruisePools[_indexRandom];

            if (pool.TryGetObject(out Bruise bruise, _bruisePrefabs[_indexRandom].GetComponent<Bruise>()))
                bruise.Play(hitPoint, normal); 
        }
    }
}