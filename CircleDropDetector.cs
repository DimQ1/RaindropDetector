using OpenCvSharp;

namespace RaindropDetector;

public class CircleDropDetector : IDropDetector
{
    public int DetectDrops(byte[] imageBytes, string outputPath)
    {
        using var src = Cv2.ImDecode(imageBytes, ImreadModes.Color);
        if (src.Empty())
        {
            return 0;
        }

        // Convert to grayscale
        using var gray = new Mat();
        Cv2.CvtColor(src, gray, ColorConversionCodes.BGR2GRAY);

        // Apply Gaussian Blur to reduce noise and improve circle detection
        Cv2.GaussianBlur(gray, gray, new Size(9, 9), 2, 2);

        // Detect circles using Hough Transform
        double dp = 1.0;
        double minDist = src.Rows / 32.0;
        double param1 = 50.0;
        double param2 = 20.0;
        int minRadius = 5;
        int maxRadius = 150;

        CircleSegment[] circles = Cv2.HoughCircles(
            gray,
            HoughModes.Gradient,
            dp,
            minDist,
            param1,
            param2,
            minRadius,
            maxRadius
        );

        // Clone src for drawing
        using var processedImage = src.Clone();

        // Draw detected circles
        foreach (var circle in circles)
        {
            Cv2.Circle(processedImage, (int)circle.Center.X, (int)circle.Center.Y, 3, Scalar.Green, -1);
            Cv2.Circle(processedImage, (int)circle.Center.X, (int)circle.Center.Y, (int)circle.Radius, Scalar.Red, 3);
        }

        // Save the result
        Cv2.ImWrite(outputPath, processedImage);

        return circles.Length;
    }
}