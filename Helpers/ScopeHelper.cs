using EFT.CameraControl;
using System.Collections.Generic;
using UnityEngine;

namespace SPTScopeTweaks.Helpers
{
    public static class ScopeHelper
    {
        private static readonly int ScalesId = Shader.PropertyToID("_Scales");

        // The lens material is shared by every scope of the same model, so it is only ever read.
        private static readonly List<(Renderer Lens, Material Source)> Optics = new();

        public static void Register(OpticSight opticSight)
        {
            Renderer lens = opticSight.LensRenderer;
            if (lens == null) return;

            Material source = lens.sharedMaterial;
            if (source == null || !source.HasProperty(ScalesId)) return;

            // Scopes of finished raids are gone by now; drop them before adding a new one
            Optics.RemoveAll(o => o.Lens == null || o.Source == null);
            Optics.Add((lens, source));
            Apply(lens, source);
        }

        public static void UpdateAll()
        {
            foreach (var (lens, source) in Optics)
            {
                if (lens != null && source != null) Apply(lens, source);
            }
        }

        // The game copies the material values into the renderer's property block on the first draw and reads only the
        // block from then on, so a change made on the material never reaches the screen.
        private static void Apply(Renderer lens, Material source)
        {
            Vector4 scales = source.GetVector(ScalesId);
            scales.y *= Plugin.EyeReliefMultiplier.Value;

            var block = new MaterialPropertyBlock();
            lens.GetPropertyBlock(block);
            block.SetVector(ScalesId, scales);
            lens.SetPropertyBlock(block);
        }
    }
}
