/*
 * Henry O'Meara
 * Suresh Muknahallipatna
 * 6/23/21
 * 
 * Josh Blaney
 * 01/19/2022
 * 
 * This file contains the functions for handling screen updates and the network connection
 * In this file functions are alphabetical and listed below:
 * - Start()
 * - Update()
 * - ChangeNumberOfGuests()
 * - CheckServerConnection()
 * - CheckWifiConnection()
 * - CloseConnection()
 * - Connect(IAsyncResult ar)
 * - EnableWifiConnectionErrorMessage()
 * - EnableServerConnectionErrorMessage()
 * - EnableMagewellErrorMessage()
 * - PrintException(string function_name, Exception e)
 * - PrintExceptionAsync(string function_name, Exception e)
 * - Reconnect()
 * - RefreshScreenJPG()
 * - ResetScreenErrorState()
 * - ResizeTex(int width, int height)
 * - SetResolution()
 * - SetScreenToErrorState()
 * - UpdateGuestMessage(int connected_clients)
 * 
 * This file is used to establish the connection to the server as well as
 * handle any errors that occur with the networking.
 * 
 * Included with this program are the following files
 * - AdjustMenu.cs 
 * - AdjustUltrasound.cs
 * - MenuBarSolver.cs
 * - MenuSolver.cs
 * - UltrasoundSolver2.cs
 * - UltrasoundViewerNtwAsync.cs (this file)
 * 
 */

using System.Collections;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using System.Net;
using System.Net.Sockets;
using System.IO;
using System.Threading;
using System;

using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SocketManager : MonoBehaviour
{
    private static TcpClient server = null;
    public static NetworkStream ns = null;
    public static BinaryReader br = null;

    private static bool connecting = false;

    private static int server_port = 50001, network_stream_timeout = 1000;
    private static string server_ip = "192.168.50.2";

    private int receiveCount = 0, ns_check_false_count = 0;

    private List<short[]> joint_list = new List<short[]>();

    private byte[] jointPos_temp = new byte[192];
    private short[] jointPos = new short[96];
    private byte[] jointPrec = new byte[32];

    /* Start()
     * Called once when the parent object is created. 
     * Initializes the rendering texture and resets networking variables.
     */
    void Start() { CloseConnection(); }

    public bool CheckForData()
    {
        if (CheckServerConnection())
        {
            try
            {
                if (ns_check_false_count > 1000) { ns_check_false_count = 0; CloseConnection(); return false; }
                if (ns.DataAvailable) { ns_check_false_count = 0; return true; }
                else { ns_check_false_count++; return false; }
            }
            catch (Exception e) { PrintException("CheckForData", e); return false; }
        }
        else { if (!connecting) { CloseConnection(); } return false; }
    }

    public byte[] ReadBytes(int data_length)
    {
        if (CheckServerConnection())
        {
            try { return br.ReadBytes(data_length); }
            catch (Exception e) { PrintException("ReadData", e); return null; }
        }
        else { return null; }
    }

    public int ReadInt()
    {
        if (CheckServerConnection())
        {
            try { return br.ReadInt32(); }
            catch (Exception e) { PrintException("ReadData", e); return 0; }
        }
        else { return 0; }
    }

    /* CheckServerConnection()
     * Checks to make sure that the networking objects are not null and then return the 
     * current TCP connection status.
     */
    private bool CheckServerConnection()
    {
        try
        {
            if (server != null && ns != null && br != null) { return server.Connected; }
            else { return false; }
        }
        catch (Exception e) { PrintException("CheckServerConnection", e); return false; }
    }

    /* CloseConnection()
     * If any networking objects are not null, close them and make then null. 
     * Then update the number of guests, check the wifi connection, and reconnect. 
     */
    public void CloseConnection()
    {
        try
        {
            if (br != null) { br.Close(); br = null; }
            if (ns != null) { ns.Close(); ns = null; }
            if (server != null) { server.Close(); server = null; }
            Reconnect();
        }
        catch (Exception e) { PrintException("CloseConnection", e); }
    }

    /* Connect(IAsyncResult ar)
     * Asynchronous callback to end the BeginConnect routine.
     */
    private static void Connect(IAsyncResult ar)
    {
        try
        {
            TcpClient s0 = (TcpClient)ar.AsyncState;
            s0.EndConnect(ar);

            if (s0.Connected) 
            {
                ns = s0.GetStream();
                ns.ReadTimeout = network_stream_timeout;
                ns.WriteTimeout = network_stream_timeout;
                ns.Write(BitConverter.GetBytes(11111111), 0, 4);
                server = s0;
                br = new BinaryReader(ns);
            }
            else { s0.Close(); }
        }
        catch (Exception e) { PrintExceptionAsync("Connect", e); }
        finally { connecting = false; }
    }

    /* PrintException(string function_name, Exception e)
	 * An error reporting routine used by all functions. The function name is printed first
     * and then the exception is printed. This does not handle the exception.
	 */
    private void PrintException(string function_name, Exception e)
    {
        Debug.Log("[ERROR] An Exception Occured In Function: " + function_name);
        Debug.LogError(e.Message);
    }

    /* PrintExceptionAsync(string function_name, Exception e)
	 * An error reporting routine used by all async functions. The function name is printed first
     * and then the exception is printed. This does not handle the exception.
	 */
    private static void PrintExceptionAsync(string function_name, Exception e)
    {
        Debug.Log("[ERROR] An Exception Occured In Function: " + function_name);
        Debug.LogError(e.Message);
    }

    /* Reconnect()
     * Creates a new TcpClient and starts the asynchronous BeginConnect routine
     */
    private static void Reconnect()
    {
        try
        {
            connecting = true;
            server = new TcpClient();
            server.BeginConnect(IPAddress.Parse(server_ip), server_port, new AsyncCallback(Connect), server);
        }
        catch (Exception e) { PrintExceptionAsync("Reconnect", e); }
    }
} 