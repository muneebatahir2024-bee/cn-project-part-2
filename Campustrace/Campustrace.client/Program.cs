using System;
using System.Net.Sockets;
using System.Text;

namespace CampusTrace
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Console.Write("Enter server IP (default " + AppConstants.DefaultHost + "): ");
            string host = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(host))
            {
                host = AppConstants.DefaultHost;
            }

            Socket clientSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);

            try
            {
                clientSocket.Connect(host.Trim(), AppConstants.ServerPort);
                Console.WriteLine("Connected to " + host.Trim() + ":" + AppConstants.ServerPort);
                Console.WriteLine("Commands: REPORT|<item>, LIST, EXIT");

                byte[] readBuffer = new byte[1024];

                while (true)
                {
                    Console.Write("> ");
                    string line = Console.ReadLine();
                    if (line == null)
                    {
                        break;
                    }

                    string trimmed = line.Trim();
                    if (trimmed.Length == 0)
                    {
                        continue;
                    }

                    if (trimmed.Equals("EXIT", StringComparison.OrdinalIgnoreCase))
                    {
                        break;
                    }

                    byte[] sendBytes = Encoding.UTF8.GetBytes(trimmed + AppConstants.MessageDelimiter);
                    clientSocket.Send(sendBytes);

                    int bytesRead = clientSocket.Receive(readBuffer);
                    if (bytesRead <= 0)
                    {
                        Console.WriteLine("Server closed connection.");
                        break;
                    }

                    string reply = Encoding.UTF8.GetString(readBuffer, 0, bytesRead).Trim();
                    Console.WriteLine("[SERVER] " + reply);
                }
            }
            catch (SocketException ex)
            {
                Console.WriteLine("Connection error: " + ex.Message);
            }
            finally
            {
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
    }
}
