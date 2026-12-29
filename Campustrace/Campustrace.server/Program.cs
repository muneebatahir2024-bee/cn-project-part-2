using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;

namespace CampusTrace
{
    public class Program
    {
        private static readonly object LogLock = new object();
        private static readonly List<string> LostReports = new List<string>();
        private static readonly object ReportsLock = new object();

        public static void Main(string[] args)
        {
            Socket listener = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            IPEndPoint localEndPoint = new IPEndPoint(IPAddress.Any, AppConstants.ServerPort);

            listener.Bind(localEndPoint);
            listener.Listen(10);

            WriteLog("[SERVER] Listening on 0.0.0.0:" + AppConstants.ServerPort);

            while (true)
            {
                Socket clientSocket = listener.Accept();
                Thread clientThread = new Thread(HandleClient);
                clientThread.IsBackground = true;
                clientThread.Start(clientSocket);
            }
        }

        private static void HandleClient(object state)
        {
            Socket clientSocket = (Socket)state;
            string remoteInfo = clientSocket.RemoteEndPoint != null
                ? clientSocket.RemoteEndPoint.ToString()
                : "unknown";

            WriteLog("[CONNECTED] " + remoteInfo);

            StringBuilder buffer = new StringBuilder();
            byte[] receiveBuffer = new byte[1024];

            try
            {
                while (true)
                {
                    int bytesRead = clientSocket.Receive(receiveBuffer);
                    if (bytesRead <= 0)
                    {
                        break;
                    }

                    string chunk = Encoding.UTF8.GetString(receiveBuffer, 0, bytesRead);
                    buffer.Append(chunk);

                    string currentText = buffer.ToString();
                    int newlineIndex = currentText.IndexOf(AppConstants.MessageDelimiter, StringComparison.Ordinal);

                    while (newlineIndex >= 0)
                    {
                        string message = currentText.Substring(0, newlineIndex).Trim();
                        currentText = currentText.Substring(newlineIndex + 1);

                        if (message.Length > 0)
                        {
                            string reply = ProcessMessage(message);
                            byte[] replyBytes = Encoding.UTF8.GetBytes(reply + AppConstants.MessageDelimiter);
                            clientSocket.Send(replyBytes);
                        }

                        newlineIndex = currentText.IndexOf(AppConstants.MessageDelimiter, StringComparison.Ordinal);
                    }

                    buffer.Clear();
                    buffer.Append(currentText);
                }
            }
            catch (SocketException ex)
            {
                WriteLog("[SOCKET ERROR] " + remoteInfo + " -> " + ex.Message);
            }
            finally
            {
                WriteLog("[DISCONNECTED] " + remoteInfo);
                try
                {
                    clientSocket.Shutdown(SocketShutdown.Both);
                }
                catch
                {
                }
                clientSocket.Close();
            }
        }

        private static string ProcessMessage(string message)
        {
            WriteLog("[RX] " + message);

            if (message.StartsWith("REPORT|", StringComparison.Ordinal))
            {
                string item = message.Substring("REPORT|".Length);
                lock (ReportsLock)
                {
                    LostReports.Add(item);
                    return "OK|SAVED|" + LostReports.Count;
                }
            }

            if (message == "LIST")
            {
                lock (ReportsLock)
                {
                    if (LostReports.Count == 0)
                    {
                        return "ITEMS|NONE";
                    }
                    return "ITEMS|" + string.Join("; ", LostReports);
                }
            }

            return "ERR|UNKNOWN_COMMAND";
        }

        private static void WriteLog(string text)
        {
            lock (LogLock)
            {
                Console.WriteLine(DateTime.Now.ToString("HH:mm:ss") + " " + text);
            }
        }
    }
}