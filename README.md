# Raindrop Detector

This is a cross-platform C# console application that detects raindrops in an image using the Hough Circle Transform.

## Prerequisites

- .NET 8.0 SDK or later
- An image containing raindrops (e.g., on a glass surface)

## How to Run

1.  Navigate to the project directory:
    ```bash
    cd RaindropDetector
    ```

2.  Run the application with the path to your image:
    ```bash
    dotnet run -- <path_to_image>
    ```
    Example:
    ```bash
    dotnet run -- input.jpg
    ```

## How it Works

The application uses **OpenCvSharp4** (a .NET wrapper for OpenCV) to process the image:
1.  **Grayscale Conversion**: Converts the image to black and white.
2.  **Gaussian Blur**: Smooths the image to reduce noise and false positives.
3.  **Hough Circle Transform**: A feature extraction technique used to detect circles. This is the "model" used for detection.

## Tuning Parameters

If the detection is not accurate, you may need to adjust the parameters in `Program.cs`:

-   `dp`: Inverse ratio of the accumulator resolution.
-   `minDist`: Minimum distance between the centers of the detected circles.
-   `param1`: Upper threshold for the internal Canny edge detector.
-   `param2`: Accumulator threshold for the circle centers at the detection stage. The smaller it is, the more false circles may be detected.
-   `minRadius` & `maxRadius`: The expected size range of the raindrops.

## Output

The application will print the number of detected raindrops and save a new image `detected_raindrops.jpg` with the detected circles drawn in red.
