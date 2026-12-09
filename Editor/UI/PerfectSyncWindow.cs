// SPDX-FileCopyrightText: 2026 motoki317
// SPDX-License-Identifier: MPL-2.0

#if NVE_HAS_NDMF
#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using com.github.hkrn.nve.runtime;
using UnityEditor;
using UnityEngine;

namespace com.github.hkrn.nve.editor.ui
{
    internal sealed class PerfectSyncWindow : EditorWindow
    {
        private const string ClipFolder = "Assets/Perfect Sync";
        private NdmfVrmExporterComponent _component = null!;
        private PerfectSync.Row[] _rows = null!;
        private Vector2 _scroll;
        private string? _error;

        private static string Text(string key) => Translator._("component.expression.perfect-sync." + key);

        internal static void Open(NdmfVrmExporterComponent component)
        {
            var window = CreateInstance<PerfectSyncWindow>();
            window._component = component;
            window._rows = PerfectSync.Plan(component);
            window.titleContent = new GUIContent(string.Format(Text("title"), component.name));
            window.minSize = new Vector2(620, 420);
            window.ShowModalUtility();
        }

        private void OnGUI()
        {
            if (!_component || _rows == null)
            {
                Close();
                return;
            }

            DrawHeader();
            DrawRows();
            var selected = _rows.Count(row => row.Selected);
            DrawSummary(selected);
            DrawButtons(selected);
        }

        private static void DrawHeader()
        {
            using var header = new EditorGUILayout.HorizontalScope(EditorStyles.toolbar);
            GUILayout.Space(22);
            Cells(Text("expression"), Text("mesh"), Text("shape"), Text("weight"));
        }

        private void DrawRows()
        {
            using var scroll = new EditorGUILayout.ScrollViewScope(_scroll);
            _scroll = scroll.scrollPosition;
            foreach (var row in _rows)
            {
                DrawRow(row);
            }
        }

        private void DrawRow(PerfectSync.Row row)
        {
            using var line = new EditorGUILayout.HorizontalScope();
            var matched = row.Status == PerfectSync.State.Matched;
            using var disabled = new EditorGUI.DisabledScope(!matched);
            row.Selected = GUILayout.Toggle(row.Selected, GUIContent.none, GUILayout.Width(18));
            var mesh = matched ? MeshPath(row.Renderer!) : StatusLabel(row.Status);
            Cells(row.Channel, mesh, row.Shape ?? "—", matched ? row.WeightLabel : "—");
        }

        private string MeshPath(SkinnedMeshRenderer renderer)
        {
            return renderer.transform == _component.transform
                ? _component.name
                : AnimationUtility.CalculateTransformPath(renderer.transform, _component.transform);
        }

        internal static string StatusLabel(PerfectSync.State status)
        {
            return status switch
            {
                PerfectSync.State.AlreadySet => Text("already-set"),
                PerfectSync.State.NotFound => Text("not-found"),
                PerfectSync.State.Inactive => Text("inactive"),
                PerfectSync.State.Ambiguous => Text("ambiguous"),
                _ => throw new ArgumentOutOfRangeException(nameof(status))
            };
        }

        private void DrawSummary(int selected)
        {
            var counts = new List<string> { string.Format(Text("count"), selected) };
            foreach (var group in _rows.Where(row => row.Status != PerfectSync.State.Matched).GroupBy(row => row.Status))
            {
                counts.Add($"{group.Count()} {StatusLabel(group.Key)}");
            }

            GUILayout.Label(string.Join(" · ", counts), EditorStyles.boldLabel);
            if (_rows.Any(row => row.Selected && row.RequiresClip))
            {
                GUILayout.Label(string.Format(Text("clips"), ClipFolder));
            }

            if (_error != null)
            {
                EditorGUILayout.HelpBox(_error, MessageType.Error);
            }
        }

        private void DrawButtons(int selected)
        {
            using var buttons = new EditorGUILayout.HorizontalScope();
            GUILayout.FlexibleSpace();
            if (GUILayout.Button(Text("cancel")))
            {
                Close();
            }

            using var disabled = new EditorGUI.DisabledScope(selected == 0);
            if (GUILayout.Button(string.Format(Text("add"), selected)))
            {
                AddSelected();
            }
        }

        private void AddSelected()
        {
            try
            {
                PerfectSync.Apply(_component, _rows, ClipFolder);
                Close();
            }
            catch (InvalidOperationException ex)
            {
                _error = ex.Message;
            }
        }

        private static void Cells(string expression, string mesh, string shape, string weight)
        {
            GUILayout.Label(expression, GUILayout.Width(150));
            GUILayout.Label(new GUIContent(mesh, mesh), GUILayout.MinWidth(140));
            GUILayout.Label(shape, GUILayout.Width(158));
            GUILayout.Label(weight, GUILayout.Width(60));
        }
    }
}
#endif
