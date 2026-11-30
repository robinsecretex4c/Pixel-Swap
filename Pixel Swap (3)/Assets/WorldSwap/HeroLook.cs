using System.IO;
using UnityEngine;

namespace PixelSwap
{
    internal enum HeroAction { Idle, Run, Jump, DoubleJump, Dash, Fall, Land, Hurt, PortalIn, PortalOut, Respawn }

    internal sealed class HeroLook
    {
        internal static readonly int[] HeroFrames = { 8, 8, 6, 8, 6, 6, 5, 6, 8, 8, 8 };
        private readonly SpriteRenderer sprite;
        private readonly Sprite[,] frames;
        private readonly Transform[] parts;
        private readonly Matrix4x4[][][] poses;
        private readonly int[] lengths;

        internal HeroLook(SpriteRenderer renderer, Texture2D atlas, int[] counts = null)
        {
            sprite = renderer;
            lengths = counts ?? HeroFrames;
            frames = new Sprite[lengths.Length, 8];
            for (int clip = 0; clip < lengths.Length; clip++)
            {
                for (int frame = 0; frame < lengths[clip]; frame++)
                {
                    Rect cell = new Rect(frame * 56, atlas.height - (clip + 1) * 64, 56, 64);
                    frames[clip, frame] = Sprite.Create(atlas, cell, new Vector2(.5f, .125f), 29f, 0, SpriteMeshType.FullRect);
                }
            }
        }

        internal HeroLook(Transform visual, TextAsset source, Material material, bool sentry = false)
        {
            using var reader = new BinaryReader(new MemoryStream(source.bytes));
            if (new string(reader.ReadChars(4)) != "PSH1")
                throw new InvalidDataException("Pixel Swap hero poses have an incompatible format.");

            int partCount = reader.ReadByte();
            int clipCount = reader.ReadByte();
            var palette = new Color[reader.ReadByte()];
            for (int i = 0; i < palette.Length; i++)
            {
                Color color = new Color(reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle());
                if (sentry && color.r > color.g * 1.4f && color.r > color.b * 1.2f)
                    color = Color.Lerp(color, new Color(.93f, .43f, .05f), .38f);
                palette[i] = color;
            }

            parts = new Transform[partCount];
            for (int part = 0; part < partCount; part++)
            {
                int faces = reader.ReadUInt16();
                var vertices = new Vector3[faces * 3];
                var colors = new Color[vertices.Length];
                var indices = new int[vertices.Length];
                for (int i = 0; i < vertices.Length; i++)
                {
                    vertices[i] = new Vector3(reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle());
                    indices[i] = i;
                }
                for (int face = 0; face < faces; face++)
                {
                    Color color = palette[reader.ReadByte()];
                    for (int corner = 0; corner < 3; corner++)
                        colors[face * 3 + corner] = color;
                }

                Mesh mesh = new Mesh { name = $"Animated mesh part {part + 1}", vertices = vertices, colors = colors, triangles = indices };
                mesh.RecalculateNormals();
                mesh.RecalculateBounds();
                GameObject piece = new GameObject(mesh.name);
                piece.transform.SetParent(visual, false);
                piece.AddComponent<MeshFilter>().sharedMesh = mesh;
                piece.AddComponent<MeshRenderer>().sharedMaterial = material;
                parts[part] = piece.transform;
            }

            poses = new Matrix4x4[clipCount][][];
            lengths = new int[clipCount];
            for (int clip = 0; clip < clipCount; clip++)
            {
                lengths[clip] = reader.ReadByte();
                poses[clip] = new Matrix4x4[lengths[clip]][];
                for (int frame = 0; frame < poses[clip].Length; frame++)
                {
                    poses[clip][frame] = new Matrix4x4[partCount];
                    for (int part = 0; part < partCount; part++)
                    {
                        Matrix4x4 pose = Matrix4x4.identity;
                        for (int row = 0; row < 3; row++)
                            for (int col = 0; col < 4; col++)
                                pose[row, col] = reader.ReadInt16() / 4096f;
                        poses[clip][frame][part] = pose;
                    }
                }
            }
        }

        internal void Show(HeroAction next, float seconds, bool faceRight)
        {
            float rate = next switch { HeroAction.Dash => 2f, HeroAction.Land => 1.8f, HeroAction.Hurt => 1.3f, _ => 1f };
            Show((int)next, seconds * rate, faceRight, next == HeroAction.Idle || next == HeroAction.Run || next == HeroAction.Fall);
        }

        internal void Show(int clip, float seconds, bool faceRight, bool loop)
        {
            int length = lengths[clip];
            float frame = loop ? Mathf.Repeat(seconds * 12f, length) : Mathf.Clamp(seconds * 12f, 0f, length - 1f);
            int index = Mathf.FloorToInt(frame);
            if (sprite != null)
            {
                sprite.sprite = frames[clip, index];
                sprite.flipX = faceRight;
                return;
            }

            Matrix4x4[] a = poses[clip][index];
            Matrix4x4[] b = poses[clip][(index + 1) % length];
            float alpha = frame - index;
            for (int i = 0; i < parts.Length; i++)
            {
                Transform part = parts[i];
                Vector3 right = Vector3.Lerp(a[i].GetColumn(0), b[i].GetColumn(0), alpha);
                Vector3 up = Vector3.Lerp(a[i].GetColumn(1), b[i].GetColumn(1), alpha);
                Vector3 forward = Vector3.Lerp(a[i].GetColumn(2), b[i].GetColumn(2), alpha);
                float handedness = Vector3.Dot(Vector3.Cross(up, forward), right) < 0f ? -1f : 1f;
                part.localPosition = Vector3.Lerp(a[i].GetColumn(3), b[i].GetColumn(3), alpha);
                part.localRotation = Quaternion.LookRotation(forward, up);
                part.localScale = new Vector3(right.magnitude * handedness, up.magnitude, forward.magnitude);
            }
        }

        internal void Dispose()
        {
            if (frames != null)
                foreach (Sprite frame in frames)
                    if (frame != null) UnityEngine.Object.Destroy(frame);
            if (parts != null)
                foreach (Transform part in parts)
                    if (part != null) UnityEngine.Object.Destroy(part.GetComponent<MeshFilter>().sharedMesh);
        }
    }
}
