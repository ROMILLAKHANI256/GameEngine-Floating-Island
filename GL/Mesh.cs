using System;
using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;

namespace CubeExplorer
{
    // Simple mesh wrapper using  float vertices with layout: pos(3), normal(3), tex(2)
    public class Mesh : IDisposable
    {
        public int Vao { get; private set; }
        public int Vbo { get; private set; }
        public int VertexCount { get; private set; }

        private bool _disposed;

        public Mesh(float[] vertices)
        {
            VertexCount = vertices.Length / 8; // 8 floats per vertex

            Vao = GL.GenVertexArray();
            Vbo = GL.GenBuffer();

            GL.BindVertexArray(Vao);
            GL.BindBuffer(BufferTarget.ArrayBuffer, Vbo);
            GL.BufferData(BufferTarget.ArrayBuffer, vertices.Length * sizeof(float), vertices, BufferUsageHint.StaticDraw);

            int stride = 8 * sizeof(float);

            // position
            GL.EnableVertexAttribArray(0);
            GL.VertexAttribPointer(0, 3, VertexAttribPointerType.Float, false, stride, 0);

            // normal
            GL.EnableVertexAttribArray(1);
            GL.VertexAttribPointer(1, 3, VertexAttribPointerType.Float, false, stride, 3 * sizeof(float));

            // texcoord
            GL.EnableVertexAttribArray(2);
            GL.VertexAttribPointer(2, 2, VertexAttribPointerType.Float, false, stride, 6 * sizeof(float));

            GL.BindVertexArray(0);
        }

        public void Render()
        {
            GL.BindVertexArray(Vao);
            GL.DrawArrays(PrimitiveType.Triangles, 0, VertexCount);
            GL.BindVertexArray(0);
        }

        public void Dispose()
        {
            if (_disposed) return;
            GL.DeleteBuffer(Vbo);
            GL.DeleteVertexArray(Vao);
            _disposed = true;
        }

        #region Factory helpers (cube / plane / pyramid)

        public static Mesh CreateCube(float size = 1f)
        {
            float s = size * 0.5f;
            float[] verts =
            {
                // positions         normals           tex
                 s, -s, -s,    1,0,0,    1,0,
                 s,  s, -s,    1,0,0,    1,1,
                 s,  s,  s,    1,0,0,    0,1,
                 s, -s, -s,    1,0,0,    1,0,
                 s,  s,  s,    1,0,0,    0,1,
                 s, -s,  s,    1,0,0,    0,0,

                -s, -s,  s,   -1,0,0,    1,0,
                -s,  s,  s,   -1,0,0,    1,1,
                -s,  s, -s,   -1,0,0,    0,1,
                -s, -s,  s,   -1,0,0,    1,0,
                -s,  s, -s,   -1,0,0,    0,1,
                -s, -s, -s,   -1,0,0,    0,0,

                -s,  s, -s,    0,1,0,    0,1,
                 s,  s, -s,    0,1,0,    1,1,
                 s,  s,  s,    0,1,0,    1,0,
                -s,  s, -s,    0,1,0,    0,1,
                 s,  s,  s,    0,1,0,    1,0,
                -s,  s,  s,    0,1,0,    0,0,

                -s, -s,  s,    0,-1,0,   0,1,
                 s, -s,  s,    0,-1,0,   1,1,
                 s, -s, -s,    0,-1,0,   1,0,
                -s, -s,  s,    0,-1,0,   0,1,
                 s, -s, -s,    0,-1,0,   1,0,
                -s, -s, -s,    0,-1,0,   0,0,

                -s, -s,  s,    0,0,1,    0,0,
                 s, -s,  s,    0,0,1,    1,0,
                 s,  s,  s,    0,0,1,    1,1,
                -s, -s,  s,    0,0,1,    0,0,
                 s,  s,  s,    0,0,1,    1,1,
                -s,  s,  s,    0,0,1,    0,1,

                 s, -s, -s,    0,0,-1,   0,0,
                -s, -s, -s,    0,0,-1,   1,0,
                -s,  s, -s,    0,0,-1,   1,1,
                 s, -s, -s,    0,0,-1,   0,0,
                -s,  s, -s,    0,0,-1,   1,1,
                 s,  s, -s,    0,0,-1,   0,1
            };
            return new Mesh(verts);
        }

        public static Mesh CreatePlane(float width = 10f, float depth = 10f, float thickness = 0.2f)
        {
            float w = width * 0.5f;
            float d = depth * 0.5f;
            float t = thickness;

            float[] verts =
            {
        // top
        -w, 0, -d,   0,1,0,   0,0,
         w, 0, -d,   0,1,0,   1,0,
         w, 0,  d,   0,1,0,   1,1,
        -w, 0, -d,   0,1,0,   0,0,
         w, 0,  d,   0,1,0,   1,1,
        -w, 0,  d,   0,1,0,   0,1,

        // bottom
        -w, -t, -d,  0,-1,0,  0,0,
         w, -t, -d,  0,-1,0,  1,0,
         w, -t,  d,  0,-1,0,  1,1,
        -w, -t, -d,  0,-1,0,  0,0,
         w, -t,  d,  0,-1,0,  1,1,
        -w, -t,  d,  0,-1,0,  0,1,

        
        // front
        -w,-t,d,  0,0,1,  0,0,
         w,-t,d,  0,0,1,  1,0,
         w, 0,d,  0,0,1,  1,1,
        -w,-t,d,  0,0,1,  0,0,
         w, 0,d,  0,0,1,  1,1,
        -w, 0,d,  0,0,1,  0,1,

        // back
        -w,-t,-d,  0,0,-1,  0,0,
         w,-t,-d,  0,0,-1,  1,0,
         w, 0,-d,  0,0,-1,  1,1,
        -w,-t,-d,  0,0,-1,  0,0,
         w, 0,-d,  0,0,-1,  1,1,
        -w, 0,-d,  0,0,-1,  0,1
    };
            return new Mesh(verts);
        }


        public static Mesh CreatePyramid(float size = 1f)
        {
            float s = size * 0.5f;
            float height = size * 1.5f; // taller pyramid

            float[] verts =
            {
        // base (flat on the plane)
        -s, 0, -s,   0,-1,0,   0,0,
         s, 0, -s,   0,-1,0,   1,0,
         s, 0,  s,   0,-1,0,   1,1,
        -s, 0, -s,   0,-1,0,   0,0,
         s, 0,  s,   0,-1,0,   1,1,
        -s, 0,  s,   0,-1,0,   0,1,

        // side 1 (front)
        -s,0,-s,    0,0.707f,-0.707f,   0,0,
         0,height,0,0,0.707f,-0.707f,   0.5f,1,
         s,0,-s,    0,0.707f,-0.707f,   1,0,

        // side 2 (right)
         s,0,-s,    0.707f,0.707f,0,    0,0,
         0,height,0,0.707f,0.707f,0,    0.5f,1,
         s,0,s,     0.707f,0.707f,0,    1,0,

        // side 3 (back)
         s,0,s,     0,0.707f,0.707f,    0,0,
         0,height,0,0,0.707f,0.707f,    0.5f,1,
        -s,0,s,     0,0.707f,0.707f,    1,0,

        // side 4 (left)
        -s,0,s,    -0.707f,0.707f,0,    0,0,
         0,height,0,-0.707f,0.707f,0,   0.5f,1,
        -s,0,-s,   -0.707f,0.707f,0,    1,0
    };
            return new Mesh(verts);
        }



        #endregion
    }

}
