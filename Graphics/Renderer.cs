using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using C3.Core;
using System;

namespace C3.Graphics
{
    /// <summary>
    /// Менеджер рендера игры
    /// </summary>
    public class Renderer
    {
        private int _vao, _vbo, _ebo;
        private ShaderManager _shaderManager;

        private readonly float[] _quadVertices =
        {
            -0.5f, -0.5f, 0f,
             0.5f, -0.5f, 0f,
             0.5f,  0.5f, 0f,
            -0.5f,  0.5f, 0f
        };

        private readonly uint[] _quadIndices = { 0, 1, 2, 2, 3, 0 };

        public void Initialize()
        {
            _shaderManager = new ShaderManager();
            _shaderManager.Initialize();

            _vao = GL.GenVertexArray();
            _vbo = GL.GenBuffer();
            _ebo = GL.GenBuffer();

            GL.BindVertexArray(_vao);

            GL.BindBuffer(BufferTarget.ArrayBuffer, _vbo);
            GL.BufferData(BufferTarget.ArrayBuffer, _quadVertices.Length * sizeof(float), _quadVertices, BufferUsageHint.StaticDraw);

            GL.BindBuffer(BufferTarget.ElementArrayBuffer, _ebo);
            GL.BufferData(BufferTarget.ElementArrayBuffer, _quadIndices.Length * sizeof(uint), _quadIndices, BufferUsageHint.StaticDraw);

            GL.VertexAttribPointer(0, 3, VertexAttribPointerType.Float, false, 3 * sizeof(float), 0);
            GL.EnableVertexAttribArray(0);
        }

        public void BeginFrame()
        {
            GL.Clear(ClearBufferMask.ColorBufferBit);
            GL.UseProgram(_shaderManager.Program);
            GL.BindVertexArray(_vao);
        }

        public void DrawQuad(float x, float y, float scale, Vector4 color)
        {
            _shaderManager.SetUniformVec2("offset", x, y);
            _shaderManager.SetUniformFloat("scale", scale);
            _shaderManager.SetUniformVec4("color", color);
            GL.DrawElements(PrimitiveType.Triangles, 6, DrawElementsType.UnsignedInt, 0);
        }

        public void RenderJudgeLines()
        {
            Vector4 judgeColor = ColorScheme.JudgeLineColor;
            const float judgeSize = 0.2f;

            foreach (GameAction col in Enum.GetValues(typeof(GameAction)))
            {
                float x = GetColumnX(col);
                DrawQuad(x, GameConstants.JudgeLineY, judgeSize, judgeColor);
            }
        }

        public void RenderNote(Note note, float progress)
        {
            float x = GetColumnX(note.Column);
            float y = MathHelper.Lerp(1.0f, GameConstants.JudgeLineY, progress);
            DrawQuad(x, y, 0.2f, ColorScheme.NoteColor);
        }

        public void RenderHealthBar(float healthPercent)
        {
            const int segments = 10;
            const float segmentWidth = 0.4f / segments;
            Vector4 lifeColor = ColorScheme.GetHealthColor(healthPercent);

            int activeSegments = (int)(segments * healthPercent);
            for (int i = 0; i < activeSegments; i++)
            {
                float offsetX = -0.8f - 0.2f + i * segmentWidth;
                DrawQuad(offsetX, 0.85f, segmentWidth, lifeColor);
            }
        }

        private float GetColumnX(GameAction column) => column switch
        {
            GameAction.Column1 => -0.3f,
            GameAction.Column2 => -0.1f,
            GameAction.Column3 => 0.1f,
            GameAction.Column4 => 0.3f,
            _ => 0
        };

        public void Dispose()
        {
            GL.DeleteBuffer(_vbo);
            GL.DeleteBuffer(_ebo);
            GL.DeleteVertexArray(_vao);
            _shaderManager.Dispose();
        }
    }
}
