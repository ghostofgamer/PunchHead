using System.Collections;
using UnityEngine;

public class HeadDamageReceiver : MonoBehaviour
{
    [SerializeField] private GameObject[] bruisePrefabs;
    [SerializeField] private float minX = 0.5f;
    [SerializeField] private float minY = 0.5f;
    [SerializeField] private HitAudioPlayer hitAudioPlayer;
    [SerializeField] private HitVisuals hitVisuals;
    
    [Header("Настройки реакции")] 
    [SerializeField] private float hitAngle = 15f;
    [SerializeField] private Transform headCenter;
    [SerializeField] private float returnSpeed = 10f;
    [SerializeField] private float hitDuration = 0.1f;
    [SerializeField] private float invertX = 1f;
    [SerializeField] private float invertY = 1f;
    
    [Header("BlendShapes (индексы в SkinnedMeshRenderer)")] 
    [SerializeField] private SkinnedMeshRenderer headMesh;
    [SerializeField] private int leftBlendShapeIndex = 0;
    [SerializeField] private int rightBlendShapeIndex = 1;
    [SerializeField] private int jawBlendShapeIndex = 2;
    [SerializeField] private int foreheadBlendShapeIndex = 3;
    
    [Header("BlendShape настройки")] 
    [SerializeField] private float hitWeight = 80f;
    [SerializeField] private float blendSpeed = 8f;

    private Quaternion _startRotation;
    private Coroutine _reactionRoutine;
    private Coroutine _soundCoroutine;

    private void Start()
    {
        _startRotation = transform.localRotation;
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                if (hit.collider.gameObject == gameObject)
                    OnHit(hit.point, hit.normal);
            }
        }
    }

    private void OnHit(Vector3 hitPoint, Vector3 hitNormal)
    {
        Vector3 center = headCenter.position;
        Vector3 localHit = transform.InverseTransformPoint(hitPoint) - transform.InverseTransformPoint(center);
        hitVisuals?.SpawnHitEffect(hitPoint, hitNormal);
        Vector3 targetEuler;
        int blendShapeIndex = -1;
        float dominanceFactor = 3f;
        float minThreshold = 0.5f;

        bool isHorizontal = Mathf.Abs(localHit.x) > minThreshold &&
                            Mathf.Abs(localHit.x) > Mathf.Abs(localHit.y) * dominanceFactor;
        bool isVertical = Mathf.Abs(localHit.y) > minThreshold &&
                          Mathf.Abs(localHit.y) > Mathf.Abs(localHit.x) * dominanceFactor;

        if (isHorizontal)
        {
            float sideYaw = localHit.x * hitAngle * invertX;
            float sidePitch = 10f;
            targetEuler = new Vector3(sidePitch, sideYaw, 0f);
        }
        else if (isVertical)
        {
            float vertPitch = 10f;
            float vertYaw = -localHit.x * hitAngle * invertX;
            targetEuler = new Vector3(vertPitch, vertYaw, 0f);
        }
        else
        {
            float sideYaw = localHit.x * hitAngle * invertX;
            float sidePitch = 10f;
            targetEuler = new Vector3(sidePitch, sideYaw, 0f);
        }

        if (_reactionRoutine != null)
            StopCoroutine(_reactionRoutine);
        
        _reactionRoutine = StartCoroutine(HitReaction(targetEuler));
        
        blendShapeIndex = GetBlendShapeIndex(localHit);

        if (blendShapeIndex >= 0)
            StartCoroutine(PlayBlendShape(blendShapeIndex));
        
        if (_soundCoroutine != null)
            StopCoroutine(_soundCoroutine);
        
        _soundCoroutine = StartCoroutine(PlayPainWithDelay(0.1f));
        SpawnBruise(hitPoint, hitNormal);
    }
    
    private int GetBlendShapeIndex(Vector3 localHit)
    {
        Vector3 globalHit = localHit - headCenter.position;
        
        if (globalHit.y > minY && globalHit.x > -5f && globalHit.x < 5f)
            return foreheadBlendShapeIndex;
        
        if (globalHit.y < minY)
            return jawBlendShapeIndex;
        
        if (globalHit.x < -minX)
            return leftBlendShapeIndex;
  
        if (globalHit.x > minX)
            return rightBlendShapeIndex;
        
        return -1;
    }

    private IEnumerator PlayPainWithDelay(float delay)
    {
        hitAudioPlayer?.PlayHitSound();
        yield return new WaitForSeconds(delay);
        hitAudioPlayer?.PlayPainSound();
    }
    
    private void SpawnBruise(Vector3 hitPoint, Vector3 hitNormal)
    {
        if (bruisePrefabs == null || bruisePrefabs.Length == 0) 
            return;

        GameObject prefab = bruisePrefabs[Random.Range(0, bruisePrefabs.Length)];
        GameObject decal = Instantiate(prefab);
        decal.transform.position = hitPoint + hitNormal * 0.01f;
        decal.transform.rotation = Quaternion.LookRotation(hitNormal);
        decal.transform.Rotate(Vector3.forward, Random.Range(0f, 360f));
        decal.transform.SetParent(headMesh.transform);
    }

    private IEnumerator HitReaction(Vector3 targetEuler)
    {
        Quaternion targetRot = Quaternion.Euler(targetEuler) * _startRotation;
        float timer = 0f;

        while (timer < hitDuration)
        {
            timer += Time.deltaTime;
            float t = timer / hitDuration;
            transform.localRotation = Quaternion.Slerp(_startRotation, targetRot, t);
            yield return null;
        }

        while (Quaternion.Angle(transform.localRotation, _startRotation) > 0.01f)
        {
            transform.localRotation =
                Quaternion.Slerp(transform.localRotation, _startRotation, Time.deltaTime * returnSpeed);
            yield return null;
        }

        transform.localRotation = _startRotation;
        _reactionRoutine = null;
    }

    private IEnumerator PlayBlendShape(int index)
    {
        float t = 0f;
        
        while (t < 1f)
        {
            t += Time.deltaTime * blendSpeed;
            headMesh.SetBlendShapeWeight(index, Mathf.Lerp(0f, hitWeight, t));
            yield return null;
        }

        t = 0f;
        
        while (t < 1f)
        {
            t += Time.deltaTime * blendSpeed;
            headMesh.SetBlendShapeWeight(index, Mathf.Lerp(hitWeight, 0f, t));
            yield return null;
        }

        headMesh.SetBlendShapeWeight(index, 0f);
    }
}