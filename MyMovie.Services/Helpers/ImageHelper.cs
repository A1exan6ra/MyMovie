using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

namespace MyMovie.Services.Helpers
{
    /// <summary>
    /// Помощник для работы с изображениями
    /// </summary>
    public static class ImageHelper
    {
        /// <summary>
        /// Изменение размера изображения с сохранением пропорций
        /// </summary>
        public static System.Drawing.Image ResizeImage(System.Drawing.Image image, int width, int height)
        {
            var destRect = new Rectangle(0, 0, width, height);
            var destImage = new Bitmap(width, height);

            destImage.SetResolution(image.HorizontalResolution, image.VerticalResolution);

            using (var graphics = Graphics.FromImage(destImage))
            {
                graphics.CompositingMode = CompositingMode.SourceCopy;
                graphics.CompositingQuality = CompositingQuality.HighQuality;
                graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                graphics.SmoothingMode = SmoothingMode.HighQuality;
                graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;

                using (var wrapMode = new ImageAttributes())
                {
                    wrapMode.SetWrapMode(WrapMode.TileFlipXY);
                    graphics.DrawImage(image, destRect, 0, 0, image.Width, image.Height, GraphicsUnit.Pixel, wrapMode);
                }
            }

            return destImage;
        }

        /// <summary>
        /// Получить уменьшенную копию изображения (для аватаров)
        /// </summary>
        public static System.Drawing.Image CreateThumbnail(System.Drawing.Image image, int size)
        {
            return ResizeImage(image, size, size);
        }

        /// <summary>
        /// Конвертировать изображение в массив байт
        /// </summary>
        public static byte[] ImageToBytes(System.Drawing.Image image, ImageFormat format)
        {
            using (var ms = new MemoryStream())
            {
                image.Save(ms, format);
                return ms.ToArray();
            }
        }

        /// <summary>
        /// Конвертировать массив байт в изображение
        /// </summary>
        public static System.Drawing.Image BytesToImage(byte[] bytes)
        {
            using (var ms = new MemoryStream(bytes))
            {
                return System.Drawing.Image.FromStream(ms);
            }
        }

        /// <summary>
        /// Проверка, что файл является изображением (по сигнатуре)
        /// </summary>
        public static bool IsImageFile(byte[] fileBytes)
        {
            if (fileBytes.Length < 8) return false;

            // JPEG
            if (fileBytes[0] == 0xFF && fileBytes[1] == 0xD8)
                return true;

            // PNG
            if (fileBytes[0] == 0x89 && fileBytes[1] == 0x50 && fileBytes[2] == 0x4E && fileBytes[3] == 0x47)
                return true;

            // GIF
            if (fileBytes[0] == 0x47 && fileBytes[1] == 0x49 && fileBytes[2] == 0x46)
                return true;

            // BMP
            if (fileBytes[0] == 0x42 && fileBytes[1] == 0x4D)
                return true;

            return false;
        }
    }
}