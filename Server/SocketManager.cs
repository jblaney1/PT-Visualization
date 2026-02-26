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
 * - Calibrator.cs
 * - CaptureData.cs
 * - CaptureProvider.cs
 * - CaptureProviderBackground.cs
 * - DataManager.cs
 * - KinectInterface.cs
 * - KinectManager.cs
 * - main.cs
 * - SocketManager.cs (current file)
 * 
 */

using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.IO;

namespace KinectServer
{
    class SocketManager
    {
        private static TcpListener listener;

        private static List<TcpClient> clients = new List<TcpClient>();
        private static List<NetworkStream> client_streams = new List<NetworkStream>();

        private IPAddress ip = IPAddress.Parse("192.168.50.2");

        private int starting_port = 50001;
        private static int client_connection_timeout = 1000;
        
        public static bool listening = false;

        /* SocketManager2()
         * The entry point for this file. This function establishes a listener.
         */
        public SocketManager()
        {
            listener = new TcpListener(new IPEndPoint(ip, starting_port));
            listener.Start();
            BeginListening();
        }

        /* AcceptClient(IAsyncResult ar)
         * An Asynchronous function to handle incoming connection requests.
         * If a surgeon is not connected the client is sent an error message
         * and the connection is closed.
         */
        private static void AcceptClient(IAsyncResult ar)
        {
            try
            {
                TcpListener listen = (TcpListener)ar.AsyncState;
                TcpClient c0 = listen.EndAcceptTcpClient(ar);
                DisplayConnectionMessage("Connection recieved from " + c0.Client.RemoteEndPoint);

                if (c0.Connected)
                {
                    c0.GetStream().WriteTimeout = client_connection_timeout;
                    c0.GetStream().ReadTimeout = client_connection_timeout;

                    BinaryReader br = new BinaryReader(c0.GetStream());
                    int header = br.ReadInt32();

                    if (header == 11111111)
                    {
                        clients.Add(c0);
                        client_streams.Add(c0.GetStream());
                    }
                    else { c0.Close(); }
                }
            }
            catch (Exception e) { PrintExceptionAsync("AcceptClient", e); }
            finally { listening = false; BeginListeningAsync(); }
        }

        /* BeginListening()
         * A function which checks the asynchronous thread status and starts
         * a new listener thread if the old one has completed processing.
         */
        private void BeginListening() { if (!listening) { listener.BeginAcceptTcpClient(new AsyncCallback(AcceptClient), listener); listening = true; } }

        /* BeginListeningAsync()
        * A function which checks the asynchronous thread status and starts
        * a new listener thread if the old one has completed processing.
        */
        private static void BeginListeningAsync() { if (!listening) { listener.BeginAcceptTcpClient(new AsyncCallback(AcceptClient), listener);  listening = true; } }

        /* CloseConnection()
         * A function used to completely close the connection stream and client
         */
        private void CloseConnection(int client)
        {
            try
            {
                TcpClient client_to_remove = clients[client];
                DisplayConnectionMessage("Connection to " + client_to_remove.Client.RemoteEndPoint + " is being closed");
                clients.RemoveAt(client);
                client_streams.RemoveAt(client);
                client_to_remove.Close();

                for(int i = 0; i < clients.Count; i++) { DisplayConnectionMessage("Connection to " + clients[i].Client.RemoteEndPoint + " is active"); }
            }
            catch (Exception e) { PrintException("CloseConnection", e); }
        }

        /* CloseAllConnections()
         * A function used to completely close the connection stream and client
         */
        public void CloseAllConnections()
        {
            for (int i = 0; i < clients.Count; i++)
            {
                try
                {
                    DisplayConnectionMessage("Closing All Connections");
                    TcpClient client_to_remove = clients[i];
                    clients.Remove(client_to_remove);
                    client_streams.Remove(client_to_remove.GetStream());
                    client_to_remove.Close();
                }
                catch (Exception e) { PrintException("CloseConnection", e); }
            }
        }

        /* Communicate()
         * A function used to send all bytes stored in byte[] data to all clients
         */
        public void Communicate(byte[] data)
        {
            if (data != null)
            {
                for (int i = 0; i < clients.Count; i++)
                {
                    try { client_streams[i].Write(data, 0, data.Length); }
                    catch (Exception e) { PrintException("Communicate", e); CloseConnection(i); }
                }
            }
            else { Console.WriteLine("No data to write"); }

        }

        /* DisplayConnectionMessage()
        * A function which breaks the normal output in a noticable way so that when
        * connections are accepted or closed there is notice.
        */
        private static void DisplayConnectionMessage(string message)
        {
            Console.WriteLine("--------------------------------------------------------");
            Console.WriteLine("\n [INFO] " + message + " \n");
            Console.WriteLine("--------------------------------------------------------");
        }

        /* PrintException(string function_name, Exception e)
         * An error reporting routine used by all functions. The function name is printed first
         * and then the exception is printed. This does not handle the exception.
         */
        private void PrintException(string function_name, Exception e)
        {
            Console.WriteLine("[ERROR] The Following Exception Occured In Function: " + function_name);
            Console.WriteLine(e);
        }

        /* PrintExceptionAsync(string function_name, Exception e)
         * An error reporting routine used by all asynchronous functions. The function name is printed first
         * and then the exception is printed. This does not handle the exception.
         */
        private static void PrintExceptionAsync(string function_name, Exception e)
        {
            Console.WriteLine("[ERROR] The Following Exception Occured In Function: " + function_name);
            Console.WriteLine(e);
        }
    }
}