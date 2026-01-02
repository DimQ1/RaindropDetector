using System;
using System.IO;
using System.Linq;

namespace RaindropDetector
{
    class Program
    {
        static void Main(string[] args)
        {
            if (args.Length == 0)
            {
                Console.WriteLine("Usage: RaindropDetector <path_to_folder>");
                return;
            }

            string folderPath = args[0];
            if (!Directory.Exists(folderPath))
            {
                Console.WriteLine($"Error: Folder not found at {folderPath}");
                return;
            }

            // Get all image files in the folder
            var imageExtensions = new[] { "*.jpg", "*.jpeg", "*.png", "*.bmp" };
            var imageFiles = imageExtensions.SelectMany(ext => Directory.GetFiles(folderPath, ext)).ToArray();

            if (imageFiles.Length == 0)
            {
                Console.WriteLine("No image files found in the folder.");
                return;
            }

            foreach (string imagePath in imageFiles)
            {
                try
                {
                    Console.WriteLine($"Processing {Path.GetFileName(imagePath)}...");

                    // Read image bytes
                    byte[] imageBytes = File.ReadAllBytes(imagePath);

                    // 6. Save the result
                    string outputPath = Path.Combine(folderPath, "detected_" + Path.GetFileName(imagePath));

                    // Detect drops using the service
                    IDropDetector detector = new CircleDropDetector();
                    int count = detector.DetectDrops(imageBytes, outputPath);

                    if (count == 0)
                    {
                        Console.WriteLine($"Error: Could not load image {Path.GetFileName(imagePath)}.");
                        continue;
                    }

                    Console.WriteLine($"Detected {count} raindrops in {Path.GetFileName(imagePath)}.");
                    Console.WriteLine($"Result saved to {outputPath}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"An error occurred processing {Path.GetFileName(imagePath)}: {ex.Message}");
                }
            }
        }
    }
}
