using System;

namespace SeamCarving
{
    // Do not change the class name or any function signature.
    // You can add helper functions inside this class if needed.
    public class SeamCarvingAlgorithms
    {
        // 1. Calculate Dual-Gradient energy for each pixel in imageMatrix [Height, Width]
        public static double[,] CalculateEnergy(RGBPixel[,] imageMatrix)
        {
            // Write your code here
            int height = imageMatrix.GetLength(0);
            int width = imageMatrix.GetLength(1);
            double[,] Energy = new double[height, width];

            for (int y = 0; y < height; y++)
            {
                int yUp = (Height == 1) ? 0 : ((y == 0) ? Height - 1 : y - 1);
                int yDown = (Height == 1) ? 0 : ((y == Height - 1) ? 0 : y + 1);

                for (int x = 0; x < width; x++)
                {
                    int xLeft = (Width == 1) ? 0 : ((x == 0) ? Width - 1 : x - 1);
                    int xRight = (Width == 1) ? 0 : ((x == Width - 1) ? 0 : x + 1);

                    RGBPixel left = imageMatrix[y, xLeft];
                    RGBPixel right = imageMatrix[y, xRight];
                    RGBPixel up = imageMatrix[yUp, x];
                    RGBPixel down = imageMatrix[yDown, x];

                    double rx = right.red - left.red;
                    double bx = right.blue - left.blue;
                    double gx = right.green - left.green;
                    double ry = down.red - up.left;
                    double by = down.blue - up.blue;
                    double gy = down.green - up.green;

                    double DX2 = (rx * rx) + (bx * bx) + (gx * gx);
                    double DY2 = (ry * ry) + (by * by) + (by * gy);

                    Energy[y, x] = Math.Sqrt(DX2, DY2);
                }
            }
            return Energy;
        }

        // 2. Find minimum vertical seam using Dynamic Programming (returns column index per row, length = Height)
        public static int[] FindVerticalSeam_DP(double[,] energyMatrix)
        {
            // Write your code here
            throw new NotImplementedException();
        }

        // 3. Find minimum vertical seam using DAG Shortest Path (returns column index per row, length = Height)
        public static int[] FindVerticalSeam_DAG(double[,] energyMatrix)
        {
            // Write your code here
            throw new NotImplementedException();
        }

        // 4. Find minimum horizontal seam using Dynamic Programming (returns row index per column, length = Width)
        public static int[] FindHorizontalSeam_DP(double[,] energyMatrix)
        {
            // Write your code here
            throw new NotImplementedException();
        }

        // 5. Remove vertical seam and return new image of size [Height, Width - 1]
        public static RGBPixel[,] RemoveVerticalSeam(RGBPixel[,] imageMatrix, int[] seam)
        {
            // Write your code here
            throw new NotImplementedException();
        }

        // 6. Remove horizontal seam and return new image of size [Height - 1, Width]
        public static RGBPixel[,] RemoveHorizontalSeam(RGBPixel[,] imageMatrix, int[] seam)
        {
            // Write your code here
            throw new NotImplementedException();
        }
    }
}
