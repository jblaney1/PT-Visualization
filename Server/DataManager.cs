/* 
 * Henry O'Meara
 * Suresh Muknahallipatna
 * 6/23/2021
 * 
 * Josh Blaney
 * 03/08/2022
 * 
 * In this file functions are alphabetical and listed below:
 * - DataManager(SocketManager2 socket, int nCams = 3, int pix = 368640)
 * - AddCalibration(bool transpose, int cam)
 * - AddMesh(byte[] xyz, byte[] rgb, byte[] joints)
 * - ByteArrayToBitmap(CaptureData data)
 * - CreateMessage(int camID, CaptureData data, Vector3 mainPelvis)
 * - FindClosestPelvis(CaptureData data)
 * - FindClosestPelvisToMain(CaptureData data, Vector3 mainPelvis, Matrix4x4 mainTrans, Matrix4x4 trans)
 * - PrintException(string function, Exception e)
 * - PrintExceptionAsync(string function, Exception e)
 * - ProcessCalibrationStream()
 * - ProcessDataStreams()
 * - ProcessFrameStream()
 * - ProcessMeshStream()
 * - SaveCalibrations()
 * - UpdateCalibration()
 * - UpdateCalibration(int camID, CaptureData data, CaptureData masterData)
 * 
 * Included with this program are the following files:
 * - Body.cs
 * - Calibrator.cs
 * - CaptureData.cs
 * - CaptureProvider.cs
 * - CaptureProviderBackground.cs
 * - DataManager.cs (current file)
 * - KinectInterface.cs
 * - KinectManager.cs
 * - main.cs
 * - SocketManager.cs
 * 
 */

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;
using System.Numerics;

namespace KinectServer
{
    class DataManager
    {
        private SocketManager sManager;            // Used to communicate with the clients

        // Integers
        private int pixels;                         // Used to store the current number of sendable pixels
        private int numCams;                        // Used to track the number of connected cameras
        private int sendCount = 0;                  // Used to track the number of successfully sent messages
        private int reduction_factor = 1;          // Used to change the dimensions of the saved images
        public int image_list_index = 0;            // Used to track the number of saved images

        // Booleans
        public bool save_messages = false;          // Used to track if saving has been enabled
        public bool save_nerf_data = true;          // Used to track if NERF required data is being saved
        public bool save_pointcloud_data = true;    // Used to track if Point Cloud required data is being saved
        private bool only_send_messages = false;    // Used to send messages when saving is disabled

        // Lists
        private List<Calibrator> calibration;       // Used to track the different camera calibrations
        private List<int> cam_update;               // Used to associate cameras to new data being saved
        private List<string> sent_messages;         // Used to store all applicable messages to be saved
        private List<string> calibrations;          // Used to store all applicable camera calibrations to be saved
        private List<byte[]> sent_xyz;              // Used to store all applicable XYZ data to be saved
        private List<byte[]> sent_rgb;              // Used to store all applicable RGB data to be saved
        private List<byte[]> sent_joints;           // Used to store all applicable Joint data to be saved
        private List<Bitmap> image_list;            // Used to store all applicable Images to be saved
        
        // Strings
        public string base_save_location = "F:/blaney/Kinect/data/20220525/1/";           // Used to create a shared location for all data to be saved

        /* DataManager()
         * DataManager constructor stores the SocketManager2 created in main locally,
         * instantiates the camera calibrators, and instantiates the lists used
         * to save the data on program close.
         */
        public DataManager(SocketManager socket, int nCams = 3, int pix = 368640)
        {
            sManager = socket;

            numCams = nCams;
            // Create list of Calibrator objects, one for each Kinect
            calibration = new List<Calibrator>(numCams);
            for (int i = 0; i < numCams; i++) { calibration.Add(new Calibrator(i)); }

            // Number of pixels in the depth camera frame
            pixels = pix;

            // If saving has been enabled initialize the Lists to store the data
            if (!only_send_messages)
            {
                cam_update = new List<int>();
                sent_messages = new List<string>();
                calibrations = new List<string>();
                sent_xyz = new List<byte[]>();
                sent_rgb = new List<byte[]>();
                sent_joints = new List<byte[]>();
                image_list = new List<Bitmap>();
            }
        }

        /* AddCalibration()
        * Stores the 4x4 transformation matrix used to transform the provided camera 
        * coordinates to global coordinates. In the Calibrator Class the transformation matrix
        * is transposed because the camera is upside down; thus, the translation vector
        * is in row 4 and the Z rotation information is in row 3. To prepare the calibration
        * matrix to be used by the NERF algorithm the Z axis is inverted and the translation 
        * vector is converted from mm to m. The calibration values are converted from integers
        * to strings and formated as comma separated values. The resulting string is stored 
        * in a List to be saved on program close.
        */
        private void AddCalibration(int cam)
        {
            string m11, m12, m13, m14, m21, m22, m23, m24, m31, m32, m33, m34, m41, m42, m43, m44;

            Matrix4x4 transform = calibration[cam].transformation;

            m11 = transform.M11.ToString() + ',';
            m12 = transform.M12.ToString() + ',';
            m13 = transform.M13.ToString() + ',';
            m14 = transform.M14.ToString() + '\n';
            m21 = transform.M21.ToString() + ',';
            m22 = transform.M22.ToString() + ',';
            m23 = transform.M23.ToString() + ',';
            m24 = transform.M24.ToString() + '\n';
            m31 = transform.M31.ToString() + ',';
            m32 = transform.M32.ToString() + ',';
            m33 = transform.M33.ToString() + ',';
            m34 = transform.M34.ToString() + '\n';
            m41 = transform.M41.ToString() + ',';
            m42 = transform.M42.ToString() + ',';
            m43 = transform.M43.ToString() + ',';
            m44 = transform.M44.ToString();

            calibrations.Add(m11 + m12 + m13 + m14 + m21 + m22 + m23 + m24 + m31 + m32 + m33 + m34 + m41 + m42 + m43 + m44);
        }

        /* AddMesh()
         * Stores the byte arrays for the xyz, rgb, and joint data in lists to be
         * saved on program close.
         */
        private void AddMesh(byte[] xyz, byte[] rgb, byte[] joints)
        {
            sent_xyz.Add(xyz);
            sent_rgb.Add(rgb);
            sent_joints.Add(joints);
        }

        /* ByteArrayToBitmap()
         * Takes the byte array data for a color image from the provided CaptureData object
         * and converts it to a Bitmap which can be scaled using the reduction_factor variable.
         */
        private Bitmap ByteArrayToBitmap(CaptureData data)
        {
            try
            {
                Bitmap bmp = new Bitmap(data.width, data.height, PixelFormat.Format32bppRgb);
                BitmapData bmpData = bmp.LockBits(new Rectangle(0, 0, bmp.Width, bmp.Height), ImageLockMode.WriteOnly, bmp.PixelFormat);
                bmpData.Stride = data.stride;
                Marshal.Copy(data.RGBImage, 0, bmpData.Scan0, data.RGBImage.Length);
                bmp.UnlockBits(bmpData);

                Bitmap bitmap = new Bitmap((Image)bmp, new Size(data.width / reduction_factor, data.height / reduction_factor));

                return bitmap;
            }
            catch (Exception e) { PrintException("ByteArrayToBitmap", e); return null; }
        }

        /* CreateMessage()
         * Creates byte arrays which can be sent using the SocketManager2 class.
         * Populates arrays containing the xyz, rgb, and joint data for a point
         * cloud representing the closest pelvis to the main camera. Individuals
         * are identified and tracked using the Kinect Body Tracker SDK. If saving
         * has been enabled the requested data is stored in a list to be saved on 
         * program close.
         */
        public void CreateMessage(int camID, CaptureData data, Vector3 mainPelvis)
        { 
            byte bodyID;
            if (camID == 0) { bodyID = FindClosestPelvis(data); }
            else { bodyID = FindClosestPelvisToMain(data, mainPelvis, calibration[0].transformation, calibration[camID].transformation); }

            List<short> xyz = new List<short>();
            List<byte> rgb = new List<byte>();

            int valid_count = 0;
            for (int pix = 0; pix < pixels; pix++)
            {
                // Check if pixel is part of body
                // Background pixels are 255 (don't correspond to any body)
                // Body pixels will generally be 0 or some other small int
                if (data.IndexMapImage[pix] == bodyID)
                {
                    Vector3 pos = new Vector3(data.PCImage[3 * pix], data.PCImage[3 * pix + 1], data.PCImage[3 * pix + 2]);
                    pos = Vector3.Transform(pos, calibration[camID].transformation);

                    // Orientation is relative to main camera when it is upside down
                    xyz.Add((short)-pos.X);     // +X is Left, -X is Right. Use -x when upside down, +x otherwise
                    xyz.Add((short)pos.Y);      // -Y is Down, +Y is Up - use y when upside down, -y otherwise
                    xyz.Add((short)pos.Z);      // +Z Forward

                    // Get color data from saved frame
                    rgb.Add(data.ColorImage[4 * pix + 2]);      // Red
                    rgb.Add(data.ColorImage[4 * pix + 1]);      // Green
                    rgb.Add(data.ColorImage[4 * pix]);          // Blue

                    valid_count++;
                }
            } 

            short[] jointPos = new short[96];
            byte[] message_jointPrec = new byte[32];

            if (data.NumOfBodies > 0 & bodyID < 3)
            {
                for (int i = 0; i < 32; i++)
                {
                    Vector3 pos = new Vector3(data.Bodies[bodyID].JointPositions3D[i].X, data.Bodies[bodyID].JointPositions3D[i].Y, data.Bodies[bodyID].JointPositions3D[i].Z);
                    pos = Vector3.Transform(pos, calibration[camID].transformation);

                    jointPos[3 * i] = (short)-pos.X;
                    jointPos[3 * i + 1] = (short)pos.Y;
                    jointPos[3 * i + 2] = (short)pos.Z;

                    message_jointPrec[i] = (byte)data.Bodies[bodyID].JointPrecisions[i];
                }
            }


            // Convert from short array to byte array which can be sent via TCP socket
            byte[] message_xyz = new byte[xyz.Count*2];  // Each item in xyz list is a short (2 bytes)
            Buffer.BlockCopy(xyz.ToArray(), 0, message_xyz, 0, message_xyz.Length);

            byte[] message_jointPos = new byte[192];
            Buffer.BlockCopy(jointPos, 0, message_jointPos, 0, message_jointPos.Length);

            string line = "Send Count: " + sendCount++ + ", Cam: " + camID + ", Bodies: " + data.NumOfBodies + ", Size: " + valid_count;

            if (sendCount % 60 == 0) { Console.WriteLine(line); }

            if ( save_messages ) 
            {
                if ( valid_count > 0 )
                {
                    if (save_nerf_data) { AddCalibration(camID); }
                    if (save_pointcloud_data) { AddMesh(message_xyz,rgb.ToArray(),message_jointPos); }

                    cam_update.Add(camID + 1);
                    image_list.Add(ByteArrayToBitmap(data));
                    sent_messages.Add(line);
                    image_list_index++;
                }
            }

#if RELEASE
            if (only_send_messages || (!only_send_messages && save_messages))
            {
                sManager.Communicate(BitConverter.GetBytes(camID));
                sManager.Communicate(BitConverter.GetBytes(valid_count)); // number of valid pixels, each valid pixel consists of 9 bytes (6 for XYZ, 3 for RGB)
                if (valid_count > 0)
                {
                    sManager.Communicate(rgb.ToArray());        // array of RGB values from valid pixels (RGBRGBRGBRGB)
                    sManager.Communicate(message_xyz);          // array of XYZ values from valid pixels (XYZXYZXYZXYZ)
                    sManager.Communicate(message_jointPos);     // array of XYZ values from valid joints (XYZXYZXYZXYZ)
                    sManager.Communicate(message_jointPrec);
                }
            }
#endif
        }      

        /* FindClosestPelvis()
         * This function iterates through all of the pelvis found by the 
         * Kinect Body Tracking SDK and records the index of the one 
         * estimated to be the closest to the main camera. This function
         * is only used for the main camera.
         */
        public static byte FindClosestPelvis(CaptureData data)

        {
            try
            {
                if (data.NumOfBodies == 0) { return 200; }

                float dist = 0.0f;
                float min = float.MaxValue;
                byte closestID = 200;

                for (byte i = 0; i < data.NumOfBodies; i++)
                {
                    dist = data.Bodies[i].JointPositions3D[0].Z;

                    if (dist < min)
                    {
                        min = dist;
                        closestID = i;
                    }
                }

                return closestID;
            }
            catch (IndexOutOfRangeException e) { PrintExceptionAsync("FindClosestPelvis", e); return 0; }

        }

        /* FindClosestPelvisToMain()
         * This function iterates through all of the pelvis found by the 
         * Kinect Body Tracking SDK and records the index of the one 
         * estimated to be the closest to the main camera. This function
         * is used for secondary cameras.
         */
        private byte FindClosestPelvisToMain(CaptureData data, Vector3 mainPelvis, Matrix4x4 mainTrans, Matrix4x4 trans)
        {
            try
            {
                float dist = 0.0f;
                float min = float.MaxValue;
                byte closestID = 200;

                Vector3 pos;
                Vector3 mainPos;

                for (byte i = 0; i < data.NumOfBodies; i++)
                {
                    pos = Vector3.Transform(data.Bodies[i].JointPositions3D[0], trans);
                    mainPos = Vector3.Transform(mainPelvis, mainTrans);

                    dist = Vector3.Distance(pos, mainPos);

                    if (dist < min && dist < 300) // Only render if within one foot of closest pelvis to main camera
                    {
                        min = dist;
                        closestID = i;
                    }
                }

                return closestID;
            }
            catch (IndexOutOfRangeException e) { PrintException("FindClosestPelvisToMain", e); return 0; }
        }

        /* PrintException()
         * An error reporting routine used by all functions. The function name is printed first
         * and then the exception is printed. This does not handle the exception.
         */
        private void PrintException(string function, Exception e)
        {
            Console.WriteLine("[ERROR] - Function " + function + " has encountered the following error:");
            Console.WriteLine(e);
        }

        /* PrintExceptionAsync()
         * An error reporting routine used by all asynchronous functions. The function name is
         * printed first and then the exception is printed. This does not handle the exception.
         */
        private static void PrintExceptionAsync(string function, Exception e)
        {
            Console.WriteLine("[ERROR] - Function " + function + " has encountered the following error:");
            Console.WriteLine(e);
        }

        /* ProcessCalibrationStream()
         * Used to save all the strings in calibrations. Each index should have a 4x4 Matrix transform
         * stored as a string of comma separated values.
         */
        private void ProcessCalibrationStream()
        {
            try
            {
                int number_of_calibrations = calibrations.Count - 10;
                for (int i = 10; i < number_of_calibrations; i++) { File.WriteAllText(base_save_location + "calibrations/" + cam_update[i] + "/"  + i + ".csv", calibrations[i]); }
            }
            catch (Exception e) { PrintException("ProcessFrameStream", e); }
        }

        /* ProcessDataStreams()
         * Used on program close to start the save functions for the selected data.
         */
        public void ProcessDataStreams()
        {
            File.WriteAllLines(base_save_location + "_messages.csv", sent_messages.ToArray());
            if (save_nerf_data) { ProcessCalibrationStream(); }
            if (save_pointcloud_data) { ProcessMeshStream(); }
            ProcessFrameStream();
        }

        /* ProcessFameStream()
         * Used to save all the Bitmaps stored in image_list. Each index should have an image from one camera.
         */
        private void ProcessFrameStream()
        {
            try
            {
                int number_of_images = image_list.Count - 10;
                for (int i = 10; i < number_of_images; i++) { image_list[i].Save(base_save_location + "images/" + cam_update[i] + "/" + i + ".jpg"); }
            }
            catch (Exception e) { PrintException("ProcessFrameStream", e); }
        }

        /* ProcessMeshStream()
         * Used to convert the byte arrays of the mesh data (xyz, rgb, and joint positions)
         * into integers and then to a string of comma separated values. The resulting string
         * is padded to 21846 values and then saved.
         */
        private void ProcessMeshStream() 
        {
            try
            {
                string[] xrj;
                int len_xyz, number_of_cam_updates = cam_update.Count - 10;
                for (int i = 10; i < number_of_cam_updates; i++) 
                {
                    len_xyz = sent_xyz[i].Length / 6;

                    xrj = new string[21846];

                    for (int j = 0; j < 21846; j++) 
                    { 
                        if (j < 96)
                        {
                            xrj[j] = BitConverter.ToInt16(sent_xyz[i], 6*j) + "," + BitConverter.ToInt16(sent_xyz[i], 6*j + 2) + "," + BitConverter.ToInt16(sent_xyz[i], 6*j + 4) + ","
                                     + (int)sent_rgb[i][3*j] + "," + (int)sent_rgb[i][3*j + 1] + "," + (int)sent_rgb[i][3*j + 2] + ","
                                     + BitConverter.ToInt16(sent_joints[i], j + 2);
                        }
                        else if (j < len_xyz)
                        {
                            xrj[j] = BitConverter.ToInt16(sent_xyz[i], 6*j) + "," + BitConverter.ToInt16(sent_xyz[i], 6*j + 2) + "," + BitConverter.ToInt16(sent_xyz[i], 6*j + 4) + ","
                                     + (int)sent_rgb[i][3*j] + "," + (int)sent_rgb[i][3*j + 1] + "," + (int)sent_rgb[i][3*j+2];
                        }
                        else
                        {
                            xrj[j] = "0,0,0,0,0,0";
                        }
                    }

                    File.WriteAllLines(base_save_location + "meshes/" + cam_update[i] + "/" + i + ".csv", xrj);
                }
            }
            catch (Exception e) { PrintException("ProcessMeshStream", e); }
        }

        /* SaveCalibrations()
         *  Used on program close to save the current camera calibrations. This function does not prepare
         *  data for use in machine learning.
         */
        public void SaveCalibrations()
        {
            Console.WriteLine("Saving calibration files.");
            for (int i = 0; i < numCams; i++)
            {
                calibration[i].SaveCalibration(i);
            }
        }

        /* UpdateCalibration()
         * Updates the 4x4 transform matrix for all of the cameras
         */
        public void UpdateCalibration() { for (int i = 0; i < numCams; i++) { calibration[i].UpdateViewTransform(); } }

        /* UpdateCalibration()
         * Updates the 4x4 transform matrix for one of the secondary cameras
         */
        public void UpdateCalibration(int camID, CaptureData data, CaptureData masterData)
        {
            calibration[camID].UpdateCamOffsetTransform(data, masterData);
        }
    }
}


