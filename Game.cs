using System;
using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;
using OpenTK.Windowing.GraphicsLibraryFramework;

namespace CubeExplorer
{
    public class Game : GameWindow
    {
        private Shader _shader;
        private Mesh _cubeMesh, _floorMesh, _pyramidMesh;
        private Texture _floorTex;
        private Texture _cubeTex;
        private Texture _pyramidTex;
        private Camera _camera;

        private bool _cursorLocked = true;
        private Vector3 _lightPos = new Vector3(2f, 3f, 2f);
        private Vector3 _lightColor = Vector3.One;
        private bool _lightOn = true;

        public Game(OpenTK.Windowing.Desktop.GameWindowSettings gws, NativeWindowSettings nws) : base(gws, nws) { }

        protected override void OnLoad()
        {
            base.OnLoad();
            GL.Enable(EnableCap.DepthTest);

            // shaders (placeing these under project Shaders/)
            _shader = new Shader("Shaders/vertex.glsl", "Shaders/fragment.glsl");
            _shader.Use();
            _shader.SetInt("texture0", 0);

            // meshes
            _cubeMesh = Mesh.CreateCube(1f);
            _floorMesh = Mesh.CreatePlane(12f, 12f);
            _pyramidMesh = Mesh.CreatePyramid(1f);

            // textures (placed a floor.jpeg in Assets/)
            try { _floorTex = new Texture("Assets/floor.jpeg"); }
            catch (Exception)
            {
                // if texture is not found, will still run but floor will be looking untextured
                _floorTex = null;
                Console.WriteLine("Assets/floor.png not found — continuing without floor texture.");
            }

            try { _cubeTex = new Texture("Assets/brick.jpeg"); }
            catch (Exception) { _cubeTex = null; Console.WriteLine("brick.png missing"); }

            try { _pyramidTex = new Texture("Assets/gold.jpg"); }
            catch (Exception) { _pyramidTex = null; Console.WriteLine("gold.jpg missing"); }


            // camera
            _camera = new Camera(new Vector3(0, 1.6f, 6f), Size.X / (float)Size.Y);

            CursorState = CursorState.Grabbed;
        }

        protected override void OnUpdateFrame(FrameEventArgs args)
        {
            base.OnUpdateFrame(args);
            if (!IsFocused) return;

            var input = KeyboardState;
            if (input.IsKeyDown(Keys.Escape)) Close();

            // toggling cursor lock
            if (input.IsKeyPressed(Keys.Tab))
            {
                _cursorLocked = !_cursorLocked;
                CursorState = _cursorLocked ? CursorState.Grabbed : CursorState.Normal;
            }

            // toggling light for day/night effect
            if (input.IsKeyPressed(Keys.E)) _lightOn = !_lightOn;

            // moving the light with arrow keys
            float delta = (float)args.Time;
            if (input.IsKeyDown(Keys.Up)) _lightPos.Z -= 2f * delta;
            if (input.IsKeyDown(Keys.Down)) _lightPos.Z += 2f * delta;
            if (input.IsKeyDown(Keys.Left)) _lightPos.X -= 2f * delta;
            if (input.IsKeyDown(Keys.Right)) _lightPos.X += 2f * delta;

            // camera's input
            _camera.HandleKeyboard(input, (float)args.Time);
            _camera.HandleMouse(MouseState, _cursorLocked);
            _camera.HandleScroll(MouseState);
        }

        protected override void OnRenderFrame(FrameEventArgs args)
        {
            base.OnRenderFrame(args);

            if (_lightOn)
                GL.ClearColor(0.5f, 0.75f, 1.0f, 1.0f); 
            else
                GL.ClearColor(0.05f, 0.05f, 0.1f, 1.0f); 

            GL.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);

            _shader.Use();

            // passing common uniforms
            _shader.SetMatrix4("view", _camera.GetViewMatrix());
            _shader.SetMatrix4("projection", _camera.GetProjectionMatrix());
            _shader.SetVector3("viewPos", _camera.Position);
            _shader.SetVector3("lightPos", _lightPos);
            if (_lightOn)
            {
                _shader.SetVector3("lightColor", new Vector3(1.3f, 1.25f, 1.1f));
                _shader.SetFloat("ambientStrength", 0.6f);
                _shader.SetFloat("specularStrength", 1.5f);
            }
            else
            {
                _shader.SetVector3("lightColor", new Vector3(0.2f, 0.2f, 0.25f)); 
                _shader.SetFloat("ambientStrength", 0.3f);
                _shader.SetFloat("specularStrength", 0.5f);
            }
            _shader.SetFloat("ambientStrength", 0.6f);
            _shader.SetFloat("specularStrength", 1.5f);
            _shader.SetInt("shininess", 8);
            _shader.SetInt("hasTexture", _floorTex != null ? 1 : 0);

            float time = (float)GLFW.GetTime();
            float height = MathF.Sin(time) * 0.25f;
            float planeY = -0.5f + height;

            _shader.SetInt("hasTexture", _floorTex != null ? 1 : 0);
            if (_floorTex != null) _floorTex.Use(TextureUnit.Texture0);
            var floorModel = Matrix4.CreateTranslation(0, planeY, 0);
            _shader.SetMatrix4("model", floorModel);
            _floorMesh.Render();

            if (_cubeTex != null) _cubeTex.Use(TextureUnit.Texture0);
            else GL.BindTexture(TextureTarget.Texture2D, 0);
            _shader.SetInt("hasTexture", _cubeTex != null ? 1 : 0);
            Vector3[] cubePositions = {
                new Vector3(0, 1.5f, 0),
                new Vector3(2f, 2f, -1.5f),
                new Vector3(-2.0f, 1.8f, -1.0f),
            };

            for (int i = 0; i < cubePositions.Length; i++)
            {
                var pos = cubePositions[i];
                float rot = (float)GLFW.GetTime() * (0.5f + i * 0.2f);
                var model = Matrix4.CreateRotationY(rot) * Matrix4.CreateTranslation(pos);
                _shader.SetMatrix4("model", model);
                _cubeMesh.Render();
            }


            _shader.SetInt("hasTexture", _pyramidTex != null ? 1 : 0);
            if (_pyramidTex != null) _pyramidTex.Use(TextureUnit.Texture0);




            Vector3[] pyramidPositions = {
                new Vector3(-3f, planeY, -3f),
                new Vector3(0f, planeY, -3f),
                new Vector3(3f, planeY, -3f)
            };

            float scaleY = 2.5f;
            float bobHeight = MathF.Sin(time) * 0.05f;

            for (int i = 0; i < pyramidPositions.Length; i++)
            {
                var pos = pyramidPositions[i];
                var scale = Matrix4.CreateScale(2.0f, scaleY, 2.0f);
                var translation = Matrix4.CreateTranslation(pos.X, pos.Y + bobHeight, pos.Z);
                var model = scale * translation;
                _shader.SetMatrix4("model", model);
                _pyramidMesh.Render();
            }









            SwapBuffers();
        }

        protected override void OnResize(ResizeEventArgs e)
        {
            base.OnResize(e);
            GL.Viewport(0, 0, Size.X, Size.Y);
            _camera.AspectRatio = Size.X / (float)Size.Y;
        }

        protected override void OnUnload()
        {
            base.OnUnload();
            _cubeMesh.Dispose();
            _floorMesh.Dispose();
            _pyramidMesh.Dispose();
            _shader.Dispose();
            _floorTex?.Dispose();
        }
    }
}
