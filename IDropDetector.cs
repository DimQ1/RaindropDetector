using OpenCvSharp;

namespace RaindropDetector;

public interface IDropDetector
{
    int DetectDrops(byte[] imageBytes, string outputPath);
}