using System;
using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Microsoft.Win32;

namespace pr29
{
    public partial class MainWindow : Window
    {
        private BitmapSource? _sourceBitmap;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void OpenImage_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog
            {
                Filter = "Изображения|*.jpg;*.jpeg;*.png;*.bmp"
            };

            if (dialog.ShowDialog() == true)
            {
                BitmapImage bitmap = new BitmapImage();
                bitmap.BeginInit();
                bitmap.UriSource = new Uri(dialog.FileName);
                bitmap.CacheOption = BitmapCacheOption.OnLoad;
                bitmap.EndInit();

                _sourceBitmap = new FormatConvertedBitmap(bitmap, PixelFormats.Bgra32, null, 0);
                MainImage.Source = _sourceBitmap;
            }
        }

        private void SaveImage_Click(object sender, RoutedEventArgs e)
        {
            if (MainImage.Source is not BitmapSource bitmapToSave)
            {
                MessageBox.Show("Нет изображения для сохранения.");
                return;
            }

            SaveFileDialog dialog = new SaveFileDialog
            {
                Filter = "PNG Image|*.png|BMP Image|*.bmp|JPEG Image|*.jpg",
                FileName = "result"
            };

            if (dialog.ShowDialog() == true)
            {
                BitmapEncoder encoder = Path.GetExtension(dialog.FileName).ToLower() switch
                {
                    ".bmp" => new BmpBitmapEncoder(),
                    ".jpg" or ".jpeg" => new JpegBitmapEncoder(),
                    _ => new PngBitmapEncoder()
                };

                encoder.Frames.Add(BitmapFrame.Create(bitmapToSave));
                using FileStream stream = new FileStream(dialog.FileName, FileMode.Create);
                encoder.Save(stream);
            }
        }

        private void ProcessPixels(Action<byte[], int, int, int> pixelOperation)
        {
            if (_sourceBitmap == null)
            {
                MessageBox.Show("Сначала откройте изображение.");
                return;
            }

            int width = _sourceBitmap.PixelWidth;
            int height = _sourceBitmap.PixelHeight;
            int stride = width * 4;
            byte[] pixels = new byte[height * stride];

            _sourceBitmap.CopyPixels(pixels, stride, 0);

            pixelOperation(pixels, width, height, stride);

            WriteableBitmap wb = new WriteableBitmap(width, height, 96, 96, PixelFormats.Bgra32, null);
            wb.WritePixels(new Int32Rect(0, 0, width, height), pixels, stride, 0);

            MainImage.Source = wb;
        }

        private void RedChannel_Click(object sender, RoutedEventArgs e)
        {
            ProcessPixels((pixels, w, h, stride) =>
            {
                for (int i = 0; i < pixels.Length; i += 4)
                {
                    pixels[i] = 0;
                    pixels[i + 1] = 0;
                }
            });
        }

        private void GreenChannel_Click(object sender, RoutedEventArgs e)
        {
            ProcessPixels((pixels, w, h, stride) =>
            {
                for (int i = 0; i < pixels.Length; i += 4)
                {
                    pixels[i] = 0;
                    pixels[i + 2] = 0;
                }
            });
        }

        private void BlueChannel_Click(object sender, RoutedEventArgs e)
        {
            ProcessPixels((pixels, w, h, stride) =>
            {
                for (int i = 0; i < pixels.Length; i += 4)
                {
                    pixels[i + 1] = 0;
                    pixels[i + 2] = 0;
                }
            });
        }

        private void Negative_Click(object sender, RoutedEventArgs e)
        {
            ProcessPixels((pixels, w, h, stride) =>
            {
                for (int i = 0; i < pixels.Length; i += 4)
                {
                    pixels[i] = (byte)(255 - pixels[i]);
                    pixels[i + 1] = (byte)(255 - pixels[i + 1]);
                    pixels[i + 2] = (byte)(255 - pixels[i + 2]);
                }
            });
        }

        private void DecodeClue_Click(object sender, RoutedEventArgs e)
        {
            ProcessPixels((pixels, w, h, stride) =>
            {
                for (int i = 0; i < pixels.Length; i += 4)
                {
                    byte b = pixels[i];
                    byte g = pixels[i + 1];
                    byte r = pixels[i + 2];

                    if (r == 255 && g == 0 && b == 0)
                    {
                        pixels[i] = 255;
                        pixels[i + 1] = 255;
                        pixels[i + 2] = 255;
                    }
                    else
                    {
                        pixels[i] = 0;
                        pixels[i + 1] = 0;
                        pixels[i + 2] = 0;
                    }
                }
            });
        }
    }
}
