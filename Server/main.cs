/* 
 * Henry O'Meara
 * Suresh Muknahallipatna
 * 6/23/2021
 * 
 * Josh Blaney
 * 03/08/2022
 * 
 * Original code relies heavily on the two github repos below.
 * 
 * https://microsoft.github.io/Azure-Kinect-Sensor-SDK/master/index.html
 * https://microsoft.github.io/Azure-Kinect-Body-Tracking/release/1.1.x/index.html
 * 
 * In this file functions are alphabetical and listed below:
 * KinectServerMain()
 * DisplayKeydownMessage(string message)
 * Main(string[] args)
 * Run()
 * 
 * Included with this program are the following files:
 * - Body.cs
 * - Calibrator.cs
 * - CaptureData.cs
 * - CaptureProvider.cs
 * - CaptureProviderBackground.cs
 * - DataManager.cs
 * - KinectInterface.cs
 * - KinectManager.cs
 * - main.cs (current file)
 * - SocketManager.cs
 * 
 */

using System;
using System.IO;
using System.Numerics;

namespace KinectServer
{
    class KinectServerMain
    {
        private SocketManager sManager;     // Provides client communication
        private KinectManager kManager;     // Provides Kinect camera startup routine
        private DataManager dManager;       // Prepares data for transport

        private int cam_index = 0;          // The index of the camera being accessed
        private int number_of_cams = 3;     // The total number of cameras connected
        private int calibrate_index = 0;    // An indexer used to track how many frames have been processed since the last calibration
        private int calibrate_delay = 100;  // The maximum number of frames to wait before recalibrating the cameras

        /* KinectServerMain()
         * Instantiates the three custom classes SocketManager2, DataManager, and KinectManager
         * with the initial values defined above.
         */
        public KinectServerMain()
        {
#if RELEASE
            sManager = new SocketManager();
#endif
            kManager = new KinectManager(number_of_cams);
            dManager = new DataManager(sManager,kManager.numCams,kManager.depthPixels);

        }

        /* DisplayKeydownMessage()
         * Used to write a console message which can be easily seen during execution.
         */
        private void DisplayKeydownMessage(string message)
        {
            Console.WriteLine("--------------------------------------------------------");
            Console.WriteLine("\n [INFO] " + message + " \n");
            Console.WriteLine("--------------------------------------------------------");
        }

        /* Main()
         * The entry point for the program. Starts the program by instantiating a KinectServerMain
         * object and then calling its Run() function.
         */
        public static void Main(string[] args)
        {
#if DEBUG
            Console.WriteLine("Debug version");
#endif
            // Instantiate main
            KinectServerMain srvr = new KinectServerMain();

            srvr.Run();

#if RELEASE
            srvr.sManager.CloseAllConnections();
#endif
        }

        /* Run()
         * Starts the cameras and monitors them for new frames. Also this function watches for 
         * keyboard input so that the program can be safely closed, calibrations can be called
         * manually, and the save mode can be changed.
         */
        public void Run()
        {
            CaptureData[] camdata = new CaptureData[number_of_cams];

            // Start cameras
            kManager.StartCams(); // Properly start cameras

            Console.WriteLine("Number of cams: {0}", kManager.numCams);
            Console.WriteLine("Depth Resolution: {0}", kManager.depthPixels);

            // Bool that is set false after first capture is made
            bool first = true;
            // Operation modes
            bool capturing = true;
            bool auto_calibrate = false;

            Vector3 mainPelvis = Vector3.UnitY;
            bool mainNew = false;

            while (capturing)
            {
                if (cam_index < number_of_cams - 1) { cam_index++; }
                else { cam_index = 0; }

                if (kManager.cams[cam_index].captureProvider.GetCurrentCaptureData(ref camdata[cam_index]))
                {
                    if (first) { first = false; }
                    if (cam_index == 0) { mainNew = true; }
                    dManager.CreateMessage(cam_index, camdata[cam_index], mainPelvis);
                    if (auto_calibrate) { calibrate_index++; }
                }

                if (mainNew) // New frame from main camera
                {
                    // Get closest pelvis position in main cam
                    byte bodyID = DataManager.FindClosestPelvis(camdata[0]); //8-bit int from 0-255
                    if (bodyID < camdata[0].NumOfBodies)
                    {
                        if (!first)
                        {
                            // Find pelvis position
                            mainPelvis = camdata[0].Bodies[bodyID].JointPositions3D[0]; //JointPositions3D[0] is pelvis joint position in mm

                            // Update Calibrator static variables to transform pelvis to origin
                            Calibrator.xPos = -mainPelvis.X;
                            Calibrator.yPos = -mainPelvis.Y;
                            Calibrator.zPos = -mainPelvis.Z;
                            dManager.UpdateCalibration();
                        }
                    }
                    mainNew = false;
                }

                if (Console.KeyAvailable)
                {
                    ConsoleKeyInfo key = Console.ReadKey(true);
                    switch (key.Key)
                    {
                        case ConsoleKey.Escape: // Quit the application
                            capturing = false;

                            kManager.StopCams();            // Properly release cameras, an error will occur on the next run if this does not happen
                            dManager.SaveCalibrations();    // Save the camera calibrations

                            // If there is data to be saved, save it
                            if (dManager.image_list_index > 0)
                            {
                                if (dManager.save_nerf_data || dManager.save_pointcloud_data)
                                {
                                    if (dManager.save_nerf_data && !dManager.save_pointcloud_data) { DisplayKeydownMessage("Saving Images and Calibrations Before Exit, Please Wait..."); }
                                    else if (!dManager.save_nerf_data && dManager.save_pointcloud_data) { DisplayKeydownMessage("Saving Images and Meshes Before Exit, Please Wait..."); }
                                    else { DisplayKeydownMessage("Saving Images, Meshes, and Calibrations Before Exit, Please Wait..."); }
                                }
                                else { DisplayKeydownMessage("Saving Images Before Exit, Please Wait..."); }

                                dManager.ProcessDataStreams();
                            }

                            break;
                        case ConsoleKey.S:  // Enable save mode
                            auto_calibrate = false;
                            dManager.save_messages = true;
                            DisplayKeydownMessage("Saving Enabled");
                            break;
                        case ConsoleKey.D:  // Disable save mode
                            dManager.save_messages = false;
                            DisplayKeydownMessage("Saving Disabled");
                            break;
                        case ConsoleKey.P:  // Toggle saving point cloud data
                            dManager.save_pointcloud_data = !dManager.save_pointcloud_data;
                            DisplayKeydownMessage("Save PointCloud Data: " + dManager.save_pointcloud_data);
                            break;
                        case ConsoleKey.N:  // Toggle saving nerf data
                            dManager.save_nerf_data = !dManager.save_nerf_data;
                            DisplayKeydownMessage("Save Nerf Data: " + dManager.save_nerf_data);
                            break;
                        case ConsoleKey.C:  // Manually start the calibration routine
                            for (int i = 1; i < camdata.Length; i++) { dManager.UpdateCalibration(i, camdata[i], camdata[0]); }
                            DisplayKeydownMessage("Calibrating Cameras");
                            break;
                        case ConsoleKey.A:  // Enable automatic calibration
                            auto_calibrate = !auto_calibrate;
                            DisplayKeydownMessage("Auto Calibrate Toggled To: " + auto_calibrate);
                            break;
                        case ConsoleKey.V:
                            //DisplayKeydownMessage();
                            break;
                        default:            // Catch any unknown keys 
                            DisplayKeydownMessage("Unknown Key");
                            break;
                    }
                    while (Console.KeyAvailable)
                        Console.ReadKey(false);
                }

                if (auto_calibrate)
                {
                    if (calibrate_index > calibrate_delay)
                    {
                        DisplayKeydownMessage("Calibrating Cameras");
                        for (int i = 1; i < camdata.Length; i++) { dManager.UpdateCalibration(i, camdata[i], camdata[0]); }
                        calibrate_index = 0;
                    }
                }
            }
        }
    }
}


