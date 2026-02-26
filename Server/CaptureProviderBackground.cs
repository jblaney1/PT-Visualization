/* 
 * Henry O'Meara
 * Suresh Muknahallipatna
 * 6/23/2021
 * 
 * Josh Blaney
 * 03/08/2022
 * 
 * In this file functions are alphabetical and listed below:
 * - RunCaptureThreadAsync(int id, Device device, int depthPixels)
 * - PrintException(string function_name, Exception e)
 * 
 * Included with this program are the following files:
 * - Body.cs
 * - Calibrator.cs
 * - CaptureData.cs
 * - CaptureProvider.cs 
 * - CaptureProviderBackground.cs (current file)
 * - DataManager.cs
 * - KinectInterface.cs
 * - KinectManager.cs
 * - main.cs
 * - SocketManager.cs
 * 
 */

using System;
using System.Runtime.InteropServices;
using Microsoft.Azure.Kinect.Sensor;
using Microsoft.Azure.Kinect.BodyTracking;

namespace KinectServer
{
    class CaptureProviderBackground : CaptureProvider
    {
        bool readFirstFrame = false;
        public bool threadFinished = false;

        /* RunCaptureThreadAsync(int id, Device device, int depthPixels)
	     * Captures a frame from a camera Asynchronously and stores the results in a CaptureData structure.
	     */
        protected override void RunCaptureThreadAsync(int id, Device device, int depthPixels)
        {
            try
            {
                Console.WriteLine("Starting background thread " + id);

                var deviceCalibration = device.GetCalibration();
                var deviceTransformation = deviceCalibration.CreateTransformation();

                // Buffer allocations.
                CaptureData currentFrameData = new CaptureData(depthPixels);

                // Create body tracker
                using (Tracker tracker = Tracker.Create(deviceCalibration, new TrackerConfiguration() { ProcessingMode = TrackerProcessingMode.Gpu, SensorOrientation = SensorOrientation.Flip180 }))
                {
                    while (runCaptureThread)
                    {
                        try
                        {
                            using (Capture sensorCapture = device.GetCapture(TimeSpan.Zero))
                            {
                                // Queue latest frame from the sensor.
                                tracker.EnqueueCapture(sensorCapture, TimeSpan.Zero);
                            }
                        }
                        catch { }

                        try
                        {
                            using (Frame frame = tracker.PopResult(TimeSpan.Zero))
                            {
                                // Get number of bodies in the current frame.
                                currentFrameData.NumOfBodies = frame.NumberOfBodies;

                                // Copy bodies.
                                for (uint i = 0; i < Math.Min(currentFrameData.NumOfBodies, 3); i++)
                                {
                                    currentFrameData.Bodies[i].CopyFromBodyTrackingSdk(frame.GetBody(i));
                                }

                                if (!readFirstFrame) { readFirstFrame = true; }

                                // Convert from image to byte arrays
                                currentFrameData.IndexMapImage = frame.BodyIndexMap.Memory.Span.ToArray();
                                var pcShorts = MemoryMarshal.Cast<byte, short>(deviceTransformation.DepthImageToPointCloud(frame.Capture.Depth).Memory.Span); // Cast byte span to short span
                                currentFrameData.PCImage = pcShorts.ToArray();
                                currentFrameData.ColorImage = deviceTransformation.ColorImageToDepthCamera(frame.Capture).Memory.Span.ToArray();

                                currentFrameData.width = frame.Capture.Color.WidthPixels;
                                currentFrameData.height = frame.Capture.Color.HeightPixels;
                                currentFrameData.stride = frame.Capture.Color.StrideBytes;
                                currentFrameData.RGBImage = frame.Capture.Color.Memory.Span.ToArray();

                                // Update data variable that is being read in the UI thread.
                                SetCurrentCaptureData(ref currentFrameData);               
                            }
                        }
                        catch { }
                    }
                }
            }
            catch (Exception e) { PrintException("RunCaptureThreadAsync", e); }
            finally { threadFinished = true; }
        }

        /* PrintException(string function_name, Exception e)
	     * An error reporting routine used by all functions. The function name is printed first
         * and then the exception is printed. This does not handle the exception.
	     */
        private void PrintException(string function_name, Exception e)
        {
            Console.WriteLine("[ERROR] An Exception Occured In Function: " + function_name);
            Console.WriteLine(e.Message);
        }
    }
}
