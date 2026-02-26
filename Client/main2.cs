// Henry O'Meara
// Suresh Muknahallipatna
// 6/23/21

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using System.Net;
using System.Net.Sockets;
using System.IO; //Assemble for StreamReader and StreamWriter to control writing of text messages on a stream


public class main2 : MonoBehaviour
{
    public KinectRenderer dataRenderer;
    public SocketManager socketManager;
    public JointRenderer jointRenderer;

    private int receiveCount = 0, camID = 0, size = 0;

    private IPEndPoint ipe;

    byte[] jointPos_temp = new byte[192];
    byte[] jointPrec = new byte[32];
    short[] jointPos = new short[96];

    // Update is called each frame
    void Update()
    {
        if (socketManager.CheckForData())
        {
            try
            {
                //Read the data from the client using the NetworkStream reference Object
                camID = socketManager.ReadInt(); // Blocking, will wait until new msg received
                if (camID > 12) { socketManager.CloseConnection(); }

                // Get expected number of pixels (not the total byte count)
                size = socketManager.ReadInt();

                Debug.Log(String.Format("Receive Count: {0}, CamID: {1} Size: {2}", receiveCount++, camID, size));

                if (size > 0)
                {
                    // Each pixel RGB value is 3 bytes
                    byte[] rgb;
                    rgb = socketManager.ReadBytes(size * 3);

                    // Each pixel XYZ value is 6 bytes
                    byte[] xyz_temp;
                    xyz_temp = socketManager.ReadBytes(size * 6);
                    // Convert from bytes to shorts (each X, Y, or Z distance is 2 bytes or 1 short)
                    short[] xyz = new short[xyz_temp.Length / 2];
                    Buffer.BlockCopy(xyz_temp, 0, xyz, 0, xyz_temp.Length);

                    jointPos_temp = socketManager.ReadBytes(192);
                    jointPos = new short[96];
                    Buffer.BlockCopy(jointPos_temp, 0, jointPos, 0, jointPos_temp.Length);

                    jointPrec = socketManager.ReadBytes(32);

                    jointRenderer.UpdateJointLK(camID, jointPos, jointPrec);
                    jointRenderer.UpdateJointRK(camID, jointPos, jointPrec);
                    jointRenderer.UpdateJointLE(camID, jointPos, jointPrec);
                    jointRenderer.UpdateJointRE(camID, jointPos, jointPrec);
                    jointRenderer.UpdateJointLS(camID, jointPos, jointPrec);
                    jointRenderer.UpdateJointRS(camID, jointPos, jointPrec);


                    // Render meshes
                    dataRenderer.UpdateRendering(camID, size, rgb, xyz);
                }
            }
            catch (IOException e) { Debug.Log(String.Format("Message: " + e.Message)); }
        }
    }
}
