/* 
 * Henry O'Meara
 * Suresh Muknahallipatna
 * 6/23/2021
 * 
 * Josh Blaney
 * 03/08/2022
 * 
 * In this file functions are alphabetical and listed below:
 * - Calibrator(int cam)
 * - public void UpdateCamOffsetTransform(CaptureData camFrom, CaptureData camTo)
 * - public void UpdateViewTransform()
 * - public void UpdateTransform()
 * - public void SaveCalibration(int cam)
 * - private void PrintException(string function_name, Exception e)
 * 
 * Included with this program are the following files:
 * - Body.cs
 * - Calibrator.cs (current file)
 * - CaptureData.cs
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
using System.IO;
using System.Numerics;
using MathNet.Numerics.LinearAlgebra;
using MathNet.Numerics.LinearAlgebra.Complex;
using MathNet.Numerics.LinearAlgebra.Factorization;

namespace KinectServer
{
    class Calibrator
    {
        int numJoints = Microsoft.Azure.Kinect.BodyTracking.Skeleton.JointCount; // Number of Joints to use in calibration

        public static float xPos = 0, yPos = 0, zPos = 0;
        public static float xRot = 20, yRot = 0, zRot = 0; //xRot is used to adjust for camera tilt (-15 for tripod, 20 for ceiling mount)

        // Point at which the point clouds are rotated around by the user
        // This is the pelvis position of camera 1
        private static Vector3 centerPos = new Vector3(0f, 0f, 2700f);

        // This is the final transformation matrix that should be used when rendering points
        // This matrix also takes the desired viewing angle into account
        // (transform = transformView * transformCamTilt * transformCamOffset)
        public Matrix4x4 transformation;

        // Transformation matrix for user-defined viewing angle
        public Matrix4x4 transformView;

        // Transformation matrix to transform into main camera's 3D space
        public Matrix4x4 transformCamOffset;

        // Transformation matrix to adjust for main camera tilt
        //public static Matrix4x4 transformCamTilt = Matrix4x4.Identity;

        /* Calibrator(int cam)
	     * Loads the saved calibration information and then perform a calibration update.
	     */
        public Calibrator(int cam)
        {
            switch (cam)
                {
                case 0:
                    {
                        transformCamOffset = Matrix4x4.Identity;
                        break;
                    }
                case 1:
                    {
                        try
                        {
                            // Load calibration1to0.txt
                            using (StreamReader sr = new StreamReader("calibration1to0.txt"))
                            {
                                string line = sr.ReadLine();
                                float[] m = Array.ConvertAll(line.Split("\t"), float.Parse);
                                transformCamOffset = new Matrix4x4(m[0], m[1], m[2], m[3], m[4], m[5], m[6], m[7], m[8], m[9], m[10], m[11], m[12], m[13], m[14], m[15]);
                            }
                            Console.WriteLine("calibration1to0.txt loaded successfully");
                        }
                        catch (Exception e)
                        {
                            PrintException("Calibrator", e);
                            transformCamOffset = Matrix4x4.Identity;
                        }
                        break;
                    }
                case 2:
                    {
                        try
                        {
                            // Load calibration2to0.txt
                            using (StreamReader sr = new StreamReader("calibration2to0.txt"))
                            {
                                string line = sr.ReadLine();
                                float[] m = Array.ConvertAll(line.Split("\t"), float.Parse);
                                transformCamOffset = new Matrix4x4(m[0], m[1], m[2], m[3], m[4], m[5], m[6], m[7], m[8], m[9], m[10], m[11], m[12], m[13], m[14], m[15]);
                            }
                            Console.WriteLine("calibration2to0.txt loaded successfully");
                        }
                        catch (Exception e)
                        {
                            PrintException("Calibrator",e);
                            transformCamOffset = Matrix4x4.Identity;
                        }
                        break;
                    }
                default:
                    break;   
            }

            UpdateViewTransform();
        }

        /* UpdateCamOffsetTransform(CaptureData camFrom, CaptureData camTo)
	     * Utilizes Kabsch Algorithm and Procrustes Superimposition to find the transformation
	     * between two cameras. Finds the centroids between two cameras using the estimated 
	     * positions of the closest pelvis. Then, finds the transformation matrix to get from 
	     * the centroid of camera from to the centroid of camera to.
	     */
        public void UpdateCamOffsetTransform(CaptureData camFrom, CaptureData camTo)
        {
            // camTo is the camera space you are transforming to (i.e. master cam or ID=0)

            // Find closest body in each frame 
            Body camToBody = camTo.Bodies[camTo.ClosestBody];
            Body camFromBody = camFrom.Bodies[camFrom.ClosestBody];

            // *************************** Kabsch Algorithm *******************************
            // Variables denoted with A represent the point being transformed to
            // Variables denoted with B represent the point being transformed from 

            // Calculate the centroid of each body
            Vector3 centroidA = Vector3.Zero;   
            Vector3 centroidB = Vector3.Zero;
            
            for (int joint = 0; joint < numJoints; joint++)
            {
                centroidA += camToBody.JointPositions3D[joint];
                centroidB += camFromBody.JointPositions3D[joint];
            }

            centroidA /= numJoints;
            centroidB /= numJoints;

            // Center each body about a single axis
            Vector3[] centerA = new Vector3[numJoints];
            Vector3[] centerB = new Vector3[numJoints];

            for (int joint = 0; joint < numJoints; joint++)
            {
                centerA[joint] = camToBody.JointPositions3D[joint] - centroidA;
                centerB[joint] = camFromBody.JointPositions3D[joint] - centroidB;
            }

            // Calculate H matrix 
            // H = centeredFrom * centeredTo';
            Complex[,] H = new Complex[3,3];

            float a=0, b=0, sum;

            for (int i = 0; i < 3; i++) // row
            {

                for (int j = 0; j < 3; j++) // col
                {

                    // TODO: find way to index Vector3 or cast to float array (here or in Body)
                    sum = 0;
                    for (int joint = 0; joint < numJoints; joint++)
                    {
                        switch (j)
                        {
                            case (0):
                                a = centerA[joint].X;
                                break;
                            case (1):
                                a = centerA[joint].Y;
                                break;
                            case (2):
                                a = centerA[joint].Z;
                                break;
                        }

                        switch (i)
                        {
                            case (0):
                                b = centerB[joint].X;
                                break;
                            case (1):
                                b = centerB[joint].Y;
                                break;
                            case (2):
                                b = centerB[joint].Z;
                                break;
                        }

                        sum += a * b;
                    }
                    H[i, j] = sum;
                }
            }

            // SVD(H)
            // Use MathNet.Numerics Svd function
            Svd<Complex> svd = DenseMatrix.OfArray(H).Svd(true);

            // Get only real values of rotation matrix R
            var d = Math.Sign((svd.VT.Transpose() * svd.U.Transpose()).Real().Determinant());
            var t = CreateMatrix.DenseIdentity<Complex>(3,3);
            Complex[] p = new Complex[3] { 0, 0, d };
            t.SetColumn(2,p);
            var R = (svd.VT.Transpose() * t * svd.U.Transpose()).Real();

            transformCamOffset.M11 = (float)R[0, 0];
            transformCamOffset.M12 = (float)R[1, 0];
            transformCamOffset.M13 = (float)R[2, 0];
            transformCamOffset.M14 = 0;
            transformCamOffset.M21 = (float)R[0, 1];
            transformCamOffset.M22 = (float)R[1, 1];
            transformCamOffset.M23 = (float)R[2, 1];
            transformCamOffset.M24 = 0;
            transformCamOffset.M31 = (float)R[0, 2];
            transformCamOffset.M32 = (float)R[1, 2];
            transformCamOffset.M33 = (float)R[2, 2];
            transformCamOffset.M34 = 0;

            // Calculate translation vector T
            // T = centroidTo - R * centroidFrom
            transformCamOffset.M41 = centroidA.X - ((float)R[0, 0] * centroidB.X + (float)R[0, 1] * centroidB.Y + (float)R[0, 2] * centroidB.Z);
            transformCamOffset.M42 = centroidA.Y - ((float)R[1, 0] * centroidB.X + (float)R[1, 1] * centroidB.Y + (float)R[1, 2] * centroidB.Z);
            transformCamOffset.M43 = centroidA.Z - ((float)R[2, 0] * centroidB.X + (float)R[2, 1] * centroidB.Y + (float)R[2, 2] * centroidB.Z);
            transformCamOffset.M44 = 1;

            UpdateTransform();
        }

        /* UpdateViewTransform()
	     * Updates the cameras transformView variable.
	     */
        public void UpdateViewTransform()
        {
            // The goal is to rotate about the pelvis joint position when the user decides to spin the point cloud

            // X rotation is to adjust for main camera be tilted down
            Matrix4x4 rotateX = Matrix4x4.CreateRotationX(xRot * (float)Math.PI / 180, centerPos);
            // Y rotation is to spin around vertical axis
            Matrix4x4 rotateY = Matrix4x4.CreateRotationY(yRot * (float)Math.PI / 180, centerPos);
            Matrix4x4 translate = Matrix4x4.CreateTranslation(new Vector3(xPos,yPos,zPos));
            
            transformView = rotateX * rotateY * translate;

            UpdateTransform();
        }

        /* UpdateTransform()
	     * Updates the cameras transformation variable
	     */
        public void UpdateTransform() { transformation = transformCamOffset * transformView; }

        /* SaveCalibration(int cam)
	     * Is called on program close. Used to write the current calibrations to 
	     * text files.
	     */
        public void SaveCalibration(int cam)
        {
            string file = null;
            switch (cam)
            {
                case 1:
                    {
                        file = "calibration1to0.txt";
                        break;
                    }
                case 2:
                    {
                        file = "calibration2to0.txt";
                        break;
                    }
                default:
                    break;
            }
            if (file != null)
            {
                using (StreamWriter sw = new StreamWriter(file))
                {
                    sw.Write("{0}\t", transformCamOffset.M11);
                    sw.Write("{0}\t", transformCamOffset.M12);
                    sw.Write("{0}\t", transformCamOffset.M13);
                    sw.Write("{0}\t", transformCamOffset.M14);
                    sw.Write("{0}\t", transformCamOffset.M21);
                    sw.Write("{0}\t", transformCamOffset.M22);
                    sw.Write("{0}\t", transformCamOffset.M23);
                    sw.Write("{0}\t", transformCamOffset.M24);
                    sw.Write("{0}\t", transformCamOffset.M31);
                    sw.Write("{0}\t", transformCamOffset.M32);
                    sw.Write("{0}\t", transformCamOffset.M33);
                    sw.Write("{0}\t", transformCamOffset.M34);
                    sw.Write("{0}\t", transformCamOffset.M41);
                    sw.Write("{0}\t", transformCamOffset.M42);
                    sw.Write("{0}\t", transformCamOffset.M43);
                    sw.Write("{0}", transformCamOffset.M44);
                }
            }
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


