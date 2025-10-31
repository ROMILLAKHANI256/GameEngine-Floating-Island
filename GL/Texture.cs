using System;
using System.Drawing;
using System.Drawing.Imaging;
using OpenTK.Graphics.OpenGL4;

namespace CubeExplorer
{
    public class Texture
    {
        public readonly int Handle;

        public Texture(string path)
        {
            // Generate a handle
            Handle = GL.GenTexture();
            GL.BindTexture(TextureTarget.Texture2D, Handle);

            // Load image using System.Drawing
            using (var bitmap = new Bitmap(path))
            {
                // Fliping vertically to match OpenGL's coordinate system
                bitmap.RotateFlip(RotateFlipType.RotateNoneFlipY);

                // Locking the bitmap data
                var data = bitmap.LockBits(
                    new Rectangle(0, 0, bitmap.Width, bitmap.Height),
                    ImageLockMode.ReadOnly,
                    System.Drawing.Imaging.PixelFormat.Format32bppArgb);

                // Sending data to OpenGL
                GL.TexImage2D(TextureTarget.Texture2D,
                    level: 0,
                    internalformat: PixelInternalFormat.Rgba,
                    width: data.Width,
                    height: data.Height,
                    border: 0,
                    format: OpenTK.Graphics.OpenGL4.PixelFormat.Bgra,
                    type: PixelType.UnsignedByte,
                    pixels: data.Scan0);

                bitmap.UnlockBits(data);
            }

            // Setting texture parameters
            GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureWrapS, (int)TextureWrapMode.Repeat);
            GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureWrapT, (int)TextureWrapMode.Repeat);
            GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMinFilter, (int)TextureMinFilter.LinearMipmapLinear);
            GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMagFilter, (int)TextureMagFilter.Linear);

            // Generate all mipmaps
            GL.GenerateMipmap(GenerateMipmapTarget.Texture2D);

            // Unbind the texture
            GL.BindTexture(TextureTarget.Texture2D, 0);
        }

        public void Use(TextureUnit unit = TextureUnit.Texture0)
        {
            GL.ActiveTexture(unit);
            GL.BindTexture(TextureTarget.Texture2D, Handle);
        }

        public void Dispose()
        {
            GL.DeleteTexture(Handle);
        }
    }
}
