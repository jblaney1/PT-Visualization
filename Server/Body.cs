/* 
 * Henry O'Meara
 * Suresh Muknahallipatna
 * 6/23/2021
 * 
 * Josh Blaney
 * 03/08/2022
 * 
 * In this file functions are alphabetical and listed below:
 * - Body(int maxJointsLength)
 * - CopyFromBodyTrackingSdk(Microsoft.Azure.Kinect.BodyTracking.Body body)
 * 
 * Included with this program are the following files:
 * - Body.cs (current file)
 * - Calibrator.cs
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

using System.Numerics;
using Microsoft.Azure.Kinect.BodyTracking;

public struct Body
{
    public Vector3[] JointPositions3D;              // A List of Vector3 objects used to house the positions of all joints
    public Quaternion[] JointRotations;             // A List of Quaternion objects used to house the rotations of all joints
    public JointConfidenceLevel[] JointPrecisions;  // A List of Confidences used to track the belief that the join measurement is correct
    public uint Id;                                 // An int used to track the current body being tracked

    /* Body(int maxJointsLength)
     * A constructor used to initialize the joint tracking lists with the
     * maximum number of joints.
     */
    public Body(int maxJointsLength)
    {
        JointPositions3D = new Vector3[maxJointsLength];
        JointRotations = new Quaternion[maxJointsLength];
        JointPrecisions = new JointConfidenceLevel[maxJointsLength];

        Id = 0;
    }

    /* CopyFromBodyTrackingSdk(Microsoft.Azure.Kinect.BodyTracking.Body body)
     * A function used to populate the joint tracking lists based on the requested body.
     */
    public void CopyFromBodyTrackingSdk(Microsoft.Azure.Kinect.BodyTracking.Body body)
    {
        Id = body.Id;
        int Length = Microsoft.Azure.Kinect.BodyTracking.Skeleton.JointCount;

        for (int bodyPoint = 0; bodyPoint < Length; bodyPoint++)
        {
            JointPositions3D[bodyPoint] = body.Skeleton.GetJoint(bodyPoint).Position;
            JointRotations[bodyPoint] = body.Skeleton.GetJoint(bodyPoint).Quaternion;
            JointPrecisions[bodyPoint] = body.Skeleton.GetJoint(bodyPoint).ConfidenceLevel;
        }
    }

}

