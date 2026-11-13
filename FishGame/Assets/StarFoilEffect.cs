using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Feeds the UI/StarFoil shader per-fish data through TEXCOORD1:
///   xy = 0-1 position inside this Image's rect (aspect corrected, so atlased sprites still work)
///   z  = random phase so star fish don't all shine in sync
/// Because the data rides on vertices, every star fish can share ONE material and still batch.
/// </summary>
[RequireComponent(typeof(Graphic))]
public class StarFoilEffect : BaseMeshEffect
{
    [SerializeField] private bool randomPhase = true;
    [SerializeField] private float phase;

    protected override void OnEnable()
    {
        if (randomPhase) phase = Random.Range(0f, 100f);
        base.OnEnable(); // marks the mesh dirty

        var canvas = graphic != null ? graphic.canvas : null;
        if (canvas != null)
            canvas.additionalShaderChannels |= AdditionalCanvasShaderChannels.TexCoord1;
    }

    public override void ModifyMesh(VertexHelper vh)
    {
        if (!IsActive()) return;

        Rect r = graphic.rectTransform.rect;
        if (r.width <= 0f || r.height <= 0f) return;
        float aspect = r.width / r.height;

        UIVertex v = default;
        for (int i = 0; i < vh.currentVertCount; i++)
        {
            vh.PopulateUIVertex(ref v, i);
            float nx = (v.position.x - r.xMin) / r.width;
            float ny = (v.position.y - r.yMin) / r.height;
            v.uv1 = new Vector4(nx * aspect, ny, phase, 0f);
            vh.SetUIVertex(v, i);
        }
    }
}
