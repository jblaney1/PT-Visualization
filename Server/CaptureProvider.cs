/* 
 * Henry O'Meara
 * Suresh Muknahallipatna
 * 6/23/2021
 * 
 * Josh Blaney
 * 03/08/2022
 * 
 * In this file functions are alphabetical and listed below:
 * - public void StartCaptureThread(int id, Device device, int depthPixels)
 * - protected abstract void RunCaptureThreadAsync(int id, Device device, int depthPixels)
 * - public void StopClientThread()
 * - public void SetCurrentCaptureData(ref CaptureData currentCaptureData)
 * - public bool GetCurrentCaptureData(ref CaptureData dataBuffer)
 * 
 * Included with this program are the following files:
 * - Body.cs
 * - Calibrator.cs
 * - CaptureData.cs
 * - CaptureProvider.cs (current file)
 * - CaptureProviderBackground.cs
 * - DataManager.cs
 * - KinectInterface.cs
 * - KinectManager.cs
 * - main.cs
 * - SocketManager.cs
 * 
 */

using System.Threading.Tasks;
using Microsoft.Azure.Kinect.Sensor;

namespace KinectServer
{
    abstract class CaptureProvider
    {
        protected volatile bool runCaptureThread;
        private CaptureData frame = new CaptureData();
        private bool latest = false;
        object lockObj = new object();

        /* StartCaptureThread(int id, Device device, int depthPixels)
	     * 
	     */
        public void StartCaptureThread(int id, Device device, int depthPixels)
        {
            runCaptureThread = true;
            Task.Run(() => RunCaptureThreadAsync(id, device, depthPixels));
        }

        /* RunCaptureThreadAsync(int id, Device device, int depthPixels)
	     * 
	     */
        protected abstract void RunCaptureThreadAsync(int id, Device device, int depthPixels);

        /* StopClientThread()
	     * 
	     */
        public void StopClientThread() { runCaptureThread = false; }

        /* SetCurrentCaptureData(ref CaptureData currentCaptureData)
	     * 
	     */
        public void SetCurrentCaptureData(ref CaptureData currentCaptureData)
        {
            lock (lockObj)
            {
                frame = currentCaptureData;
                latest = true;
            }
        }

        /* GetCurrentCaptureData(ref CaptureData dataBuffer)
	     * 
	     */
        public bool GetCurrentCaptureData(ref CaptureData dataBuffer)
        {
            lock (lockObj)
            {
                dataBuffer = frame;
                bool result = latest;
                latest = false;
                return result;
            }
        }
    }
}
