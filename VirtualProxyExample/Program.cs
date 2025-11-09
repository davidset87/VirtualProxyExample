using System;
using System.Threading;

namespace VirtualProxyExample
{
    
    public interface IImage
    {
        void Display();
    }

    public class RealImage : IImage
    {
        private string _filename;

        public RealImage(string filename)
        {
            _filename = filename;
            LoadImageFromDisk();
        }

        private void LoadImageFromDisk()
        {
            Console.WriteLine($"🔄 Loading image: {_filename}...");
            Thread.Sleep(2000); 
            Console.WriteLine($"✅ Image {_filename} loaded successfully!");
        }

        public void Display()
        {
            Console.WriteLine($"🎨 Displaying image: {_filename}");
        }
    }

    public class ImageProxy : IImage
    {
        private string _filename;
        private RealImage _realImage; 
        private bool _isLoaded = false;

        public ImageProxy(string filename)
        {
            _filename = filename;
            Console.WriteLine($"📄 Proxy created for: {_filename} (real image not loaded yet)");
        }

        public void Display()
        {
            if (!_isLoaded)
            {
                _realImage = new RealImage(_filename);
                _isLoaded = true;
            }
            _realImage.Display();
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== VIRTUAL PROXY DEMONSTRATION ===\n");

            Console.WriteLine("1. Creating image proxies...");
            IImage image1 = new ImageProxy("photo1.jpg");
            IImage image2 = new ImageProxy("photo2.jpg");
            IImage image3 = new ImageProxy("photo3.jpg");

            Console.WriteLine("\nAll proxies created instantly! No heavy loading yet.\n");

            Console.WriteLine("2. First display - images will load now:");
            image1.Display(); 
            Console.WriteLine();

            Console.WriteLine("3. Second display - no loading needed:");
            image1.Display(); 
            image2.Display(); 
            Console.WriteLine();

            Console.WriteLine("4. Display all images:");
            image1.Display(); 
            image2.Display(); 
            image3.Display();

            Console.WriteLine("\n=== PROGRAM COMPLETED ===");
            Console.ReadLine();
        }
    }
}