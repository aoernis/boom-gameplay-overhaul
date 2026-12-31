using System;
using ManagedDoom;
using ManagedDoom.Video;
using Unity.Collections;
using UnityEngine;
using Renderer = ManagedDoom.Video.Renderer;

namespace Aoernis.Boom
{
    internal sealed class UnityVideo : IVideo, IDisposable
    {
        // Any larger and the engine hides the status bar (health, ammo). The keys that enlarge the
        // view are easy to hit by accident and the size is saved, so the HUD would stay lost.
        private const int LargestSizeWithStatusBar = 7;

        private readonly Renderer _renderer;
        private readonly byte[] _columns;

        public Texture2D Texture { get; }

        public UnityVideo(Config config, GameContent content)
        {
            config.video_gamescreensize = Math.Min(config.video_gamescreensize, LargestSizeWithStatusBar);
            _renderer = new Renderer(config, content);
            _columns = new byte[4 * _renderer.Width * _renderer.Height];
            Texture = new Texture2D(_renderer.Width, _renderer.Height, TextureFormat.RGBA32, false)
            {
                name = "BoomScreen",
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp
            };
        }

        public unsafe void Render(ManagedDoom.Doom doom, Fixed frameFrac)
        {
            _renderer.Render(doom, _columns, frameFrac);

            // The engine draws column by column from the top; Unity wants rows from the bottom.
            var width = _renderer.Width;
            var height = _renderer.Height;
            NativeArray<uint> pixels = Texture.GetPixelData<uint>(0);
            fixed (byte* bytes = _columns)
            {
                var source = (uint*)bytes;
                for (var y = 0; y < height; y++)
                {
                    var row = (height - 1 - y) * width;
                    for (var x = 0; x < width; x++)
                    {
                        pixels[row + x] = source[x * height + y];
                    }
                }
            }
            Texture.Apply(false);
        }

        public void InitializeWipe() => _renderer.InitializeWipe();
        public bool HasFocus() => Application.isFocused;
        public void Dispose() => UnityEngine.Object.Destroy(Texture);

        public int WipeBandCount => _renderer.WipeBandCount;
        public int WipeHeight => _renderer.WipeHeight;
        public int MaxWindowSize => LargestSizeWithStatusBar;
        public int WindowSize { get => _renderer.WindowSize; set => _renderer.WindowSize = value; }
        public bool DisplayMessage { get => _renderer.DisplayMessage; set => _renderer.DisplayMessage = value; }
        public int MaxGammaCorrectionLevel => _renderer.MaxGammaCorrectionLevel;
        public int GammaCorrectionLevel { get => _renderer.GammaCorrectionLevel; set => _renderer.GammaCorrectionLevel = value; }
    }
}
