using System;
using System.IO;
using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;

namespace CubeExplorer
{
    public class Shader : IDisposable
    {
        public int Handle { get; private set; }
        private bool _disposed;

        public Shader(string vertexPath, string fragmentPath)
        {
            var vertexSrc = File.ReadAllText(vertexPath);
            var fragmentSrc = File.ReadAllText(fragmentPath);

            int vert = GL.CreateShader(ShaderType.VertexShader);
            GL.ShaderSource(vert, vertexSrc);
            GL.CompileShader(vert);
            GL.GetShader(vert, ShaderParameter.CompileStatus, out var vStatus);
            if (vStatus == 0) throw new Exception($"Vertex shader compile error: {GL.GetShaderInfoLog(vert)}");

            int frag = GL.CreateShader(ShaderType.FragmentShader);
            GL.ShaderSource(frag, fragmentSrc);
            GL.CompileShader(frag);
            GL.GetShader(frag, ShaderParameter.CompileStatus, out var fStatus);
            if (fStatus == 0) throw new Exception($"Fragment shader compile error: {GL.GetShaderInfoLog(frag)}");

            Handle = GL.CreateProgram();
            GL.AttachShader(Handle, vert);
            GL.AttachShader(Handle, frag);
            GL.LinkProgram(Handle);
            GL.GetProgram(Handle, GetProgramParameterName.LinkStatus, out var linkStatus);
            if (linkStatus == 0) throw new Exception($"Program link error: {GL.GetProgramInfoLog(Handle)}");

            GL.DetachShader(Handle, vert);
            GL.DetachShader(Handle, frag);
            GL.DeleteShader(vert);
            GL.DeleteShader(frag);
        }

        public void Use() => GL.UseProgram(Handle);

        public void SetInt(string name, int value) => GL.Uniform1(GetLocation(name), value);
        public void SetFloat(string name, float value) => GL.Uniform1(GetLocation(name), value);
        public void SetVector3(string name, Vector3 v) => GL.Uniform3(GetLocation(name), v);
        public void SetMatrix4(string name, Matrix4 m) => GL.UniformMatrix4(GetLocation(name), false, ref m);

        private int GetLocation(string name) => GL.GetUniformLocation(Handle, name);

        protected virtual void Dispose(bool disposing)
        {
            if (!_disposed)
            {
                GL.DeleteProgram(Handle);
                _disposed = true;
            }
        }

        ~Shader() => Dispose(false);
        public void Dispose() { Dispose(true); GC.SuppressFinalize(this); }
    }
}
