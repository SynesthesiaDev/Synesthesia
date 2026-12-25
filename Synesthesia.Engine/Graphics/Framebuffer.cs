// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System.Numerics;
using System.Runtime.InteropServices;
using Silk.NET.OpenGL;

namespace Synesthesia.Engine.Graphics;

[StructLayout(LayoutKind.Auto)]
public readonly record struct Framebuffer(
    uint Fbo,
    uint ResolveFbo,
    uint ColorTexture,
    uint ColorRbo,
    uint DepthStencil,
    Vector2 Size,
    PixelFormat PixelFormat
);
