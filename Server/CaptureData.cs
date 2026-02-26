/* 
 * Henry O'Meara
 * Suresh Muknahallipatna
 * 6/23/2021
 * 
 * Josh Blaney
 * 03/08/2022
 * 
 * In this file functions are alphabetical and listed below:
 * - CaptureData(int depthImageSize = 1024 * 1024, int maxBodiesCount = 3)
 * 
 * Included with this program are the following files:
 * - Body.cs
 * - Calibrator.cs
 * - CaptureData.cs (current file)
 * - CaptureProvider.cs
 * - CaptureProviderBackground.cs
 * - DataManager.cs
 * - KinectInterface.cs
 * - KinectManager.cs
 * - main.cs
 * - SocketManager.cs
 * 
 */

using System;
using Microsoft.Azure.Kinect.Sensor;

public struct CaptureData
{
    public byte[] IndexMapImage { get; set; }   // Used to track the pixels which correspond to bodies
    public short[] PCImage { get; set; }        // Used to house the depth image depth information for transmission
    public byte[] ColorImage { get; set; }      // Used to house the depth image color information for transmission 
    public int width { get; set; }              // Used to track the RGBImage width for conversion from Bitmap to Image
    public int height { get; set; }             // Used to track the RGBImage height for conversion from Bitmap to Image
    public int stride { get; set; }             // Used to track the RGBImage stride for conversion from Bitmap to Image
    public byte[] RGBImage { get; set; }        // Used to house the byte array representing the saveable RGB image
    public uint NumOfBodies { get; set; }       // Used to track the number of visible bodies
    public uint ClosestBody { get; set; }       // Used to track the id of the closest body to the main camera
    public Body[] Bodies { get; set; }          // Used to track the joints of as many bodies as possible

    /* CaptureData(int depthImageSize, int maxBodiesCount)
     * The constructor, used to set the initial values for the CaptureData data structure.
     */
    public CaptureData(int depthImageSize = 1024 * 1024, int maxBodiesCount = 3)
    {
        
        IndexMapImage = new byte[depthImageSize];   // The segmentation map showing which pixels belong to which bodies
        PCImage = new short[depthImageSize * 3];    // 3 channel depth image (XYZ)
        ColorImage = new byte[depthImageSize * 4];  // 4 channel depth image with color (RGBA)
        Bodies = new Body[maxBodiesCount];          // An array used to track the visible bodies
        RGBImage = null;                            // 32 Bit Per Pixel RGB image used to save the image during data output

        // Default values for integers and floats is 0
        NumOfBodies = 0;
        ClosestBody = 0;
        width = 0;
        height = 0;
        stride = 0;
        
        // Establish blank body variables based on the maximum number of joints available in the Body Tracking SDK
        for (int i = 0; i < maxBodiesCount; i++)
        {
            Bodies[i] = new Body(Microsoft.Azure.Kinect.BodyTracking.Skeleton.JointCount);
        }
    }
}

