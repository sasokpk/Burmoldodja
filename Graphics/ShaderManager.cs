using OpenTK.Graphics.OpenGL4;
using System;
using OpenTK.Mathematics;

namespace C3.Graphics
{
    /// <summary>
    /// Менеджер шейдеров
    /// </summary>
    public class ShaderManager
    {
        private int _program;

        private const string VertexShaderSource = @"
            #version 330 core
            layout (location = 0) in vec3 aPos;
            uniform vec2 offset;
            uniform float scale;
            void main()
            {
                gl_Position = vec4(aPos.xy * scale + offset, 0.0, 1.0);
            }";

        private const string FragmentShaderSource = @"
            #version 330 core
            out vec4 FragColor;
            uniform vec4 color;
            void main()
            {
                FragColor = color;
            }";

        public int Program => _program;

        public void Initialize()
        {
            int vertexShader = CompileShader(VertexShaderSource, ShaderType.VertexShader);
            int fragmentShader = CompileShader(FragmentShaderSource, ShaderType.FragmentShader);

            _program = GL.CreateProgram();
            GL.AttachShader(_program, vertexShader);
            GL.AttachShader(_program, fragmentShader);
            GL.LinkProgram(_program);

            GL.DeleteShader(vertexShader);
            GL.DeleteShader(fragmentShader);

            CheckProgramErrors();
        }

        private int CompileShader(string source, ShaderType type)
        {
            int shader = GL.CreateShader(type);
            GL.ShaderSource(shader, source);
            GL.CompileShader(shader);

            GL.GetShader(shader, ShaderParameter.CompileStatus, out int success);
            if (success == 0)
            {
                string infoLog = GL.GetShaderInfoLog(shader);
                throw new Exception($"Shader compilation failed ({type}): {infoLog}");
            }

            return shader;
        }

        private void CheckProgramErrors()
        {
            GL.GetProgram(_program, GetProgramParameterName.LinkStatus, out int success);
            if (success == 0)
            {
                string infoLog = GL.GetProgramInfoLog(_program);
                throw new Exception($"Program linking failed: {infoLog}");
            }
        }

        public void SetUniformVec2(string name, float x, float y)
        {
            int location = GL.GetUniformLocation(_program, name);
            GL.Uniform2(location, x, y);
        }

        public void SetUniformFloat(string name, float value)
        {
            int location = GL.GetUniformLocation(_program, name);
            GL.Uniform1(location, value);
        }

        public void SetUniformVec4(string name, Vector4 vec)
        {
            int location = GL.GetUniformLocation(_program, name);
            GL.Uniform4(location, vec);
        }

        public void Dispose()
        {
            GL.DeleteProgram(_program);
        }
    }
}
