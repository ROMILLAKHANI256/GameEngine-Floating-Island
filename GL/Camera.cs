using System;
using OpenTK.Mathematics;
using OpenTK.Windowing.GraphicsLibraryFramework;

namespace CubeExplorer
{
    public class Camera
    {
        public Vector3 Position;
        public Vector3 Front;
        public Vector3 Up;
        public float Fov { get; private set; }
        public float AspectRatio { get; set; }

        private float _yaw = -90f;
        private float _pitch = 0f;
        private float _sensitivity = 0.18f;
        private float _speed = 3.0f;
        private bool _firstMove = true;
        private Vector2 _lastMousePos;

        public Camera(Vector3 startPosition, float aspectRatio)
        {
            Position = startPosition;
            Front = -Vector3.UnitZ;
            Up = Vector3.UnitY;
            Fov = 45f;
            AspectRatio = aspectRatio;
        }

        public Matrix4 GetViewMatrix() => Matrix4.LookAt(Position, Position + Front, Up);
        public Matrix4 GetProjectionMatrix() => Matrix4.CreatePerspectiveFieldOfView(MathHelper.DegreesToRadians(Fov), AspectRatio, 0.1f, 100f);

        public void HandleKeyboard(KeyboardState keys, float delta)
        {
            float velocity = _speed * delta;
            var right = Vector3.Normalize(Vector3.Cross(Front, Up));

            if (keys.IsKeyDown(Keys.W)) Position += Front * velocity;
            if (keys.IsKeyDown(Keys.S)) Position -= Front * velocity;
            if (keys.IsKeyDown(Keys.A)) Position -= right * velocity;
            if (keys.IsKeyDown(Keys.D)) Position += right * velocity;
            if (keys.IsKeyDown(Keys.Space)) Position += Up * velocity;
            if (keys.IsKeyDown(Keys.LeftControl)) Position -= Up * velocity;

            if (keys.IsKeyDown(Keys.LeftShift)) _speed = 6.0f; else _speed = 3.0f;
        }

        public void HandleMouse(MouseState mouse, bool cursorLocked)
        {
            if (!cursorLocked) { _firstMove = true; return; }

            var pos = mouse.Position;
            if (_firstMove)
            {
                _lastMousePos = pos;
                _firstMove = false;
            }
            else
            {
                var deltaX = pos.X - _lastMousePos.X;
                var deltaY = pos.Y - _lastMousePos.Y;
                _lastMousePos = pos;

                _yaw += deltaX * _sensitivity;
                _pitch -= deltaY * _sensitivity;
                _pitch = Math.Clamp(_pitch, -89f, 89f);

                Vector3 front;
                front.X = MathF.Cos(MathHelper.DegreesToRadians(_yaw)) * MathF.Cos(MathHelper.DegreesToRadians(_pitch));
                front.Y = MathF.Sin(MathHelper.DegreesToRadians(_pitch));
                front.Z = MathF.Sin(MathHelper.DegreesToRadians(_yaw)) * MathF.Cos(MathHelper.DegreesToRadians(_pitch));
                Front = Vector3.Normalize(front);
            }
        }

        public void HandleScroll(MouseState mouse)
        {
            Fov -= mouse.ScrollDelta.Y;
            Fov = Math.Clamp(Fov, 30f, 90f);
        }
    }
}
