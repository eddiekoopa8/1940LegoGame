using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class BuildingSystem : MonoBehaviour
{
    public const float CellSize = 1f;
    public const float zOffset = 0f;

    [SerializeField] private BuildingData brickData1;

    [SerializeField] private BuildingPreview previewPrefab;
    [SerializeField] private Building brickPrefab;

    public BuildingGrid grid;

    private BuildingPreview preview;

    private void Update()
    {
        Vector3 mousePos = GetMouseWorldPosition();

        if (preview != null)
        {
            HandlePreview(new Vector3(mousePos.x, mousePos.y + (zOffset * 2), mousePos.z));
        }
        else
        {
            if (Input.GetKeyDown(KeyCode.Alpha1))
            {
                preview = CreatePreview(brickData1, mousePos);
            }
        }
    }

    private void HandlePreview(Vector3 mouseWorldPosition)
    {
        preview.transform.position = mouseWorldPosition;
        List<Vector3> brickPosition = preview.BrickModel.GetAllBrickPositions();
        bool canPlace = grid.CanPlaceBrick(brickPosition);

        if (canPlace)
        {
            preview.transform.position = GetSnappedCenterPosition(brickPosition);
            preview.ChangeState(BuildingPreview.BrickPreviewState.POSITIVE);

            if (Input.GetMouseButtonDown(0))
            {
                PlaceBrick(brickPosition);
            }
        }
        else
        {
            preview.ChangeState(BuildingPreview.BrickPreviewState.NEGATIVE);
        }

        if (Input.GetKeyDown(KeyCode.R))
        {
            preview.Rotate(90);
        }
    }

    private void PlaceBrick(List<Vector3> brickPositions)
    {
        Building brick = Instantiate(brickPrefab, preview.transform.position, Quaternion.identity);
        brick.Setup(preview.Data, preview.BrickModel.Rotation);
        grid.SetBrick(brick, brickPositions);
        Destroy(preview.gameObject);
        preview = null;
    }

    private Vector3 GetSnappedCenterPosition(List<Vector3> allBrickPositions) 
    { 
        float minX = allBrickPositions.Min(p => p.x); 
        float maxX = allBrickPositions.Max(p => p.x); 
        float minZ = allBrickPositions.Min(p => p.z); 
        float maxZ = allBrickPositions.Max(p => p.z); 

        float snappedMinX = Mathf.Floor(minX / CellSize) * CellSize; 
        float snappedMaxX = Mathf.Ceil(maxX / CellSize) * CellSize; 
        float snappedMinZ = Mathf.Floor(minZ / CellSize) * CellSize; 
        float snappedMaxZ = Mathf.Ceil(maxZ / CellSize) * CellSize; 

        float centerX = (snappedMinX + snappedMaxX) / 2f; 
        float centerZ = (snappedMinZ + snappedMaxZ) / 2f; 

        return new Vector3(centerX, grid.transform.position.y + zOffset, centerZ); }

    private Vector3 GetMouseWorldPosition()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        Plane groundPlane = new(Vector3.up, grid.transform.position);

        if (groundPlane.Raycast(ray, out float distance))
        {
            return ray.GetPoint(distance);
        }
        return Vector3.zero;
    }

    private BuildingPreview CreatePreview(BuildingData data, Vector3 position)
    {
        BuildingPreview brickPreview = Instantiate(previewPrefab, position, Quaternion.identity);
        brickPreview.Setup(data);
        return brickPreview;
    }
}
