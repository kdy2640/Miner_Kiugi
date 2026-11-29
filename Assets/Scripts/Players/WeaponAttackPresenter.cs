using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
public sealed class WeaponAttackPresenter : MonoBehaviour
{
    [SerializeField] private Material lineMaterial;
    [SerializeField, Min(0f)] private float duration = 0.12f;
    [SerializeField, Min(0.001f)] private float lineWidth = 0.06f;
    [SerializeField, Min(0.001f)] private float ringWidth = 0.12f;

    private readonly HashSet<GameObject> effects = new();

    public IEnumerator PlayDrill(Vector3 start, Vector3 end)
    {
        GameManager.Instance.Utility.Audio.PlaySFX(SFXType.Mining_Hit);
        GameObject effect = new("DrillAttack", typeof(LineRenderer));
        effect.transform.SetParent(transform, false);
        effects.Add(effect);
        LineRenderer line = effect.GetComponent<LineRenderer>();
        line.sharedMaterial = lineMaterial;
        line.useWorldSpace = true;
        line.startColor = line.endColor = new Color(1f, 0.85f, 0.1f);
        line.widthMultiplier = lineWidth;
        line.numCapVertices = 2;
        line.sortingOrder = 20;
        line.positionCount = 2;
        line.SetPosition(0, start + Vector3.back * 0.05f);
        line.SetPosition(1, end + Vector3.back * 0.05f);

        yield return new WaitForSeconds(duration);

        effects.Remove(effect);
        Destroy(effect);
    }

    public IEnumerator PlayLightning(IReadOnlyList<(Vector3 start, Vector3 end)> segments)
    {
        GameManager.Instance.Utility.Audio.PlaySFX(SFXType.Player_Dash);
        GameObject effect = new("LightningAttack");
        effect.transform.SetParent(transform, false);
        effects.Add(effect);
        foreach (var segment in segments)
        {
            GameObject segmentObject = new("Segment", typeof(LineRenderer));
            segmentObject.transform.SetParent(effect.transform, false);
            LineRenderer line = segmentObject.GetComponent<LineRenderer>();
            line.sharedMaterial = lineMaterial;
            line.useWorldSpace = true;
            line.startColor = line.endColor = new Color(0.15f, 0.6f, 1f);
            line.widthMultiplier = lineWidth;
            line.numCapVertices = 2;
            line.sortingOrder = 20;
            line.positionCount = 2;
            line.SetPosition(0, segment.start + Vector3.back * 0.05f);
            line.SetPosition(1, segment.end + Vector3.back * 0.05f);
        }

        yield return new WaitForSeconds(duration);

        effects.Remove(effect);
        Destroy(effect);
    }

    public IEnumerator PlayExplosion(Vector3 center, float radius)
    {
        GameManager.Instance.Utility.Audio.PlaySFX(SFXType.Return_ObstacleMine);
        GameObject effect = new("MissileExplosion", typeof(LineRenderer));
        effect.transform.SetParent(transform, false);
        effects.Add(effect);
        LineRenderer line = effect.GetComponent<LineRenderer>();
        line.sharedMaterial = lineMaterial;
        line.useWorldSpace = true;
        line.startColor = line.endColor = new Color(1f, 0.15f, 0.15f);
        line.widthMultiplier = ringWidth;
        line.sortingOrder = 20;
        line.loop = true;
        line.positionCount = 64;
        for (int i = 0; i < line.positionCount; i++)
        {
            float angle = i * Mathf.PI * 2f / line.positionCount;
            Vector3 offset = new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0f) * radius;
            line.SetPosition(i, center + offset + Vector3.back * 0.05f);
        }

        yield return new WaitForSeconds(duration);

        effects.Remove(effect);
        Destroy(effect);
    }

    public void ClearEffects()
    {
        foreach (GameObject effect in effects)
            Destroy(effect);
        effects.Clear();
    }

    private void OnDisable()
    {
        ClearEffects();
    }
}
