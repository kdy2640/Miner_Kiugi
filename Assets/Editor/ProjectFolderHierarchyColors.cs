using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Project 창에서 최상위 폴더 계열별 색상을 표시한다.
/// - Assets/Contents  : 보라
/// - Assets/Resources : 주황
/// - Assets/Scripts   : 초록
///
/// 루트 폴더가 가장 진하고, 하위 폴더로 갈수록 흰색에 가까워진다.
/// Assets/Editor 아래에 이 파일을 넣으면 자동으로 적용된다.
/// </summary>
[InitializeOnLoad]
public static class ProjectFolderHierarchyColors
{
    private static readonly Dictionary<string, Color> RootColors = new Dictionary<string, Color>(StringComparer.OrdinalIgnoreCase)
    {
        { "Contents",  new Color(0.56f, 0.38f, 0.82f) }, // 보라
        { "Resources", new Color(0.95f, 0.55f, 0.22f) }, // 주황
        { "Scripts",   new Color(0.28f, 0.68f, 0.42f) }, // 초록
    };

    // depth 0 = 루트 폴더 자체.
    // 값이 클수록 원래 색을 더 유지하고, 작을수록 흰색에 가까워진다.
    private static readonly float[] DepthStrength =
    {
        1.00f, // Root
        0.72f, // Child
        0.50f, // Grandchild
        0.34f  // Deeper
    };

    // 배경은 은은하게, 왼쪽 바는 조금 더 선명하게.
    private const float BackgroundAlpha = 0.14f;
    private const float AccentAlpha = 0.85f;
    private const float AccentWidth = 4f;

    static ProjectFolderHierarchyColors()
    {
        EditorApplication.projectWindowItemOnGUI += OnProjectWindowItemGUI;
    }

    private static void OnProjectWindowItemGUI(string guid, Rect selectionRect)
    {
        if (Event.current.type != EventType.Repaint)
            return;

        string path = AssetDatabase.GUIDToAssetPath(guid);

        if (string.IsNullOrEmpty(path) || !AssetDatabase.IsValidFolder(path))
            return;

        if (!TryGetHierarchyColor(path, out Color hierarchyColor))
            return;

        // 선택된 항목은 Unity 기본 선택 색을 가리지 않도록 배경 tint를 생략한다.
        bool isSelected = Selection.Contains(AssetDatabase.LoadMainAssetAtPath(path));

        if (!isSelected)
        {
            Color background = hierarchyColor;
            background.a = BackgroundAlpha;
            EditorGUI.DrawRect(selectionRect, background);
        }

        Rect accentRect = new Rect(
            selectionRect.x,
            selectionRect.y + 1f,
            AccentWidth,
            Mathf.Max(0f, selectionRect.height - 2f)
        );

        Color accent = hierarchyColor;
        accent.a = AccentAlpha;
        EditorGUI.DrawRect(accentRect, accent);
    }

    private static bool TryGetHierarchyColor(string assetPath, out Color color)
    {
        color = default(Color);

        string[] parts = assetPath.Split('/');

        // 최소 형태: Assets/Scripts
        if (parts.Length < 2 || !parts[0].Equals("Assets", StringComparison.OrdinalIgnoreCase))
            return false;

        string rootName = parts[1];

        if (!RootColors.TryGetValue(rootName, out Color rootColor))
            return false;

        int depth = parts.Length - 2;
        float strength = DepthStrength[Mathf.Min(depth, DepthStrength.Length - 1)];

        // 깊어질수록 흰색 쪽으로 섞어서 "옅어지는" 위계를 만든다.
        color = Color.Lerp(Color.white, rootColor, strength);
        return true;
    }
}
