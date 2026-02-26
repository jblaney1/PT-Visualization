/* 
 * Henry O'Meara
 * Suresh Muknahallipatna
 * 6/23/2021
 * 
 * Josh Blaney
 * 03/08/2022
 * 
 * In this file functions are alphabetical and listed below:
 * - KinectManager(int nCams = 3)
 * - StartCams()
 * - StopCams()
 * - SetDepthResolution()
 * 
 * Included with this program are the following files:
 * - Body.cs
 * - Calibrator.cs
 * - CaptureData.cs
 * - CaptureProvider.cs
 * - CaptureProviderBackground.cs
 * - DataManager.cs
 * - KinectInterface.cs
 * - KinectManager.cs (current file)
 * - main.cs
 * - SocketManager.cs
 * 
 */

using System;
using System.Collections.Generic;
using Microsoft.Azure.Kinect.Sensor;

namespace KinectServer
{
    class KinectManager
    {
        public int numCams;
        public DepthMode depthMode;
        public int depthPixels;
        public ColorResolution colorResolution;
        public FPS fps;
        public List<KinectInterface> cams;

        /* KinectManager(int nCams = 3)
	     * Establishes the operating parameters for the kinect cameras
	     */
        public KinectManager(int nCams = 3)
        {
            numCams = Math.Min(nCams, Device.GetInstalledCount());
            depthMode = DepthMode.NFOV_Unbinned;
            SetDepthResolution();
            colorResolution = ColorResolution.R1536p;
            fps = FPS.FPS30;
            cams = new List<KinectInterface>(numCams);
        }

        /* StartCams()
	     * 
	     */
        public void StartCams()
        {
            
            SetDepthResolution();

            for (int i = 0; i < numCams; i++)
            {
                // Populate cams member variable with child objects of KinectManager
                cams.Add(new KinectInterface(this, i));
            }

            // Start cameras (last to first)
            Console.WriteLine("Starting {0} cameras.",numCams);
            for (int i = numCams - 1; i >= 0; i--) { cams[i].StartCam(); }
        }

        /* StopCams()
	     * 
	     */
        public void StopCams()
        {
            // Stop cameras
            Console.WriteLine("Stopping {0} cameras.", numCams);
            for (int i = 0; i < numCams; i++) { cams[i].StopCam(); }
        }

        /* SetDepthResolution()
	     * 
	     */
        private void SetDepthResolution()
        {
            switch (depthMode)
            {
                case (DepthMode.NFOV_2x2Binned): { depthPixels = 320 * 288; break; }
                case (DepthMode.NFOV_Unbinned): { depthPixels = 640 * 576; break; }
                case (DepthMode.WFOV_2x2Binned): { depthPixels = 512 * 512; break; }
                case (DepthMode.WFOV_Unbinned): { depthPixels = 1024 * 1024; break; }
                case (DepthMode.PassiveIR): { depthPixels = 1024 * 1024; break; }
            }
        }

    }
}
