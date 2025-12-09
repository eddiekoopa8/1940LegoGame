using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BuildingPreview : MonoBehaviour
{
    public enum BrickPreviewState
    {
        POSITIVE,
        NEGATIVE
    }

    [SerializeField] private Material positiveMaterial;
    [SerializeField] private Material negativeMaterial;

    public BrickPreviewState State { get; private set; } = BrickPreviewState.NEGATIVE;
    public BuildingData Data { get; private set; }
    public BuildingModel BrickModel { get; private set; }

    private List<Renderer> renderers = new();
    private List<Collider> colliders = new();

    public void Setup(BuildingData data)
    {
        Data = data;
        BrickModel = Instantiate(data.Model, transform.position, Quaternion.identity, transform);
        renderers.AddRange(BrickModel.GetComponentsInChildren<Renderer>());
        colliders.AddRange(BrickModel.GetComponentsInChildren<Collider>());

        foreach (var col in colliders)
        {
            col.enabled = false;
        }

        SetPreviewMaterial(State);
    }

    public void ChangeState(BrickPreviewState newState)
    {
        if (newState == State) return;
        State = newState;
        SetPreviewMaterial(State);
    }

    public void Rotate(int rotationStep)
    {
        BrickModel.Rotate(rotationStep);
    }

    private void SetPreviewMaterial(BrickPreviewState newState)
    {
        Material previewMat = newState == BrickPreviewState.POSITIVE ? positiveMaterial : negativeMaterial;

        foreach (var rend in renderers)
        {
            Material[] mats = new Material[rend.sharedMaterials.Length];

            for (int i = 0; i < mats.Length; i++)
            {
                mats[i] = previewMat;
            }

            rend.materials = mats;
        }
    }
}
