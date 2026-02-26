/* 
 * Henry O'Meara
 * Suresh Muknahallipatna
 * 6/23/2021
 * 
 * Josh Blaney
 * 03/08/2022
 * 
 * In this file functions are alphabetical and listed below:
 * - 
 * 
 * Included with this program are the following files:
 * - Body.cs
 * - Calibrator.cs
 * - CaptureData.cs
 * - CaptureProvider.cs
 * - CaptureProviderBackground.cs
 * - DataManager.cs
 * - KinectInterface.cs (current file)
 * - KinectManager.cs
 * - main.cs
 * - SocketManager.cs
 * 
 */

using System;
using Microsoft.Azure.Kinect.Sensor;

namespace KinectServer
{
    class KinectInterface
    {
        private KinectManager manager;

        // Properties specific to an individual camera
        public int deviceIndex;
        public WiredSyncMode deviceSyncMode;
        public int subDeviceDelayUsec;

        // Members
        private Device device;
        public CaptureProviderBackground captureProvider = new CaptureProviderBackground();


        /* KinectInterface(KinectManager kManager, int id)
	     * 
	     */
        public KinectInterface(KinectManager kManager, int id)
        {
            manager = kManager;
            deviceIndex = id;
            
            if (kManager.numCams == 1) { deviceSyncMode = WiredSyncMode.Standalone; }
            else if (deviceIndex == 0) { deviceSyncMode = WiredSyncMode.Master; }
            else { deviceSyncMode = WiredSyncMode.Subordinate; }
            subDeviceDelayUsec = 500 * deviceIndex;

        }

        /* StartCam()
	     * 
	     */
        public void StartCam()
        {
            // Open camera
            device = Device.Open(deviceIndex);

            // Set manual exposure value so lighting is the same for all cameras
            device.SetColorControl(ColorControlCommand.ExposureTimeAbsolute, ColorControlMode.Manual, 10000);

            // Get parent instance for shared properties in multi-cam setup
            device.StartCameras(new DeviceConfiguration()
            {
                CameraFPS = manager.fps,
                ColorFormat = ImageFormat.ColorBGRA32,
                ColorResolution = manager.colorResolution,
                DepthMode = manager.depthMode,
                WiredSyncMode = deviceSyncMode,
                SuboridinateDelayOffMaster = TimeSpan.FromMilliseconds(subDeviceDelayUsec / 1000.0),
                SynchronizedImagesOnly = true,
            });

            StartCamCapture();
        }

        /* StartCamCapture()
	     * 
	     */
        public void StartCamCapture() { captureProvider.StartCaptureThread(deviceIndex, device, manager.depthPixels); }

        /* StopCam()
	     * 
	     */
        public void StopCam()
        {
            // Stop background thread.
            if (captureProvider != null) { captureProvider.StopClientThread(); }
            int count = 0;
            while (!captureProvider.threadFinished && count < 100000000) { count += 1; }

            // Shutdown camera
            if (device != null)
            {
                device.StopCameras();
                device.Dispose();
            }
        }
    }
}
