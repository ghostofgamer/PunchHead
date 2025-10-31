using UnityEngine;

public class SkinnedMeshColliderUpdater : MonoBehaviour
{
    private SkinnedMeshRenderer smr;
    private MeshCollider meshCollider;
    private Mesh bakedMesh;

    private void Start()
    {
        smr = GetComponent<SkinnedMeshRenderer>();
        meshCollider = GetComponent<MeshCollider>();
        bakedMesh = new Mesh();
    }

    private void LateUpdate()
    {
        smr.BakeMesh(bakedMesh);
        meshCollider.sharedMesh = null;
        meshCollider.sharedMesh = bakedMesh;
    }
}