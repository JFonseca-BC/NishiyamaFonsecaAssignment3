using UnityEngine;

[ExecuteAlways]
public class TextureTiler : MonoBehaviour
{
    public Vector2 baseTiling = Vector2.one;

    private static int BaseMapST = Shader.PropertyToID("_BaseMap_ST");

    private MaterialPropertyBlock _propBlock;
    private Vector3 _lastScale;

    private void OnEnable()
    {
        UpdateTiling();
    }

    private void Update()
    {
        if (transform.lossyScale != _lastScale)
        {
            UpdateTiling();
        }
    }

    private void OnValidate()
    {
        UpdateTiling();
    }

    private void UpdateTiling()
    {
        _lastScale = transform.lossyScale;

        if (_propBlock == null)
        {
            _propBlock = new MaterialPropertyBlock();
        }

        foreach (Transform child in transform)
        {
            Renderer rend = child.GetComponent<Renderer>();
            if (rend == null) continue;

            Vector2 tiling = GetFaceTiling(child.name, _lastScale);
            Vector4 st = new Vector4(tiling.x * baseTiling.x, tiling.y * baseTiling.y, 0f, 0f);

            rend.GetPropertyBlock(_propBlock);
            _propBlock.SetVector(BaseMapST, st);
            rend.SetPropertyBlock(_propBlock);
        }
    }

    private Vector2 GetFaceTiling(string faceName, Vector3 scale)
    {
        switch (faceName)
        {
            case "FaceEast":
            case "FaceWest":
                return new Vector2(scale.z, scale.y);
            case "FaceNorth":
            case "FaceSouth":
                return new Vector2(scale.x, scale.y);
            case "Top":
                return new Vector2(scale.x, scale.z);
            default:
                return Vector2.one;
        }
    }
}
