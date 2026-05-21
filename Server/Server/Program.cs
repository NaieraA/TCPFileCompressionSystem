using System;
using System.IO;
using System.IO.Compression;
using System.Net;
using System.Net.Sockets;
using System.Threading;

namespace Server
{
    class Program
    {
        private const int ListeningPort = 5000;

        static void Main(string[] args)
        {
            TcpListener serverListener = new TcpListener(IPAddress.Any, ListeningPort);
            serverListener.Start();
            Console.WriteLine($"Server is running on port {ListeningPort}");
            Console.WriteLine("Waiting for incoming connections...");

            try
            {
                while (true)
                {
                    TcpClient incomingClient = serverListener.AcceptTcpClient();
                    string clientAddress = ((IPEndPoint)incomingClient.Client.RemoteEndPoint).Address.ToString();
                    Console.WriteLine($"New connection from: {clientAddress}");
                    
                    Thread workerThread = new Thread(ProcessClientRequest);
                    workerThread.Start(incomingClient);
                }
            }
            catch (Exception error)
            {
                Console.WriteLine($"Server encountered an error: {error.Message}");
            }
            finally
            {
                serverListener.Stop();
            }
        }

        static void ProcessClientRequest(object clientObj)
        {
            TcpClient clientSocket = (TcpClient)clientObj;
            NetworkStream dataStream = clientSocket.GetStream();

            try
            {
                byte[] sizeInfo = ReadCompleteData(dataStream, 8);
                long incomingFileSize = BitConverter.ToInt64(sizeInfo, 0);
                Console.WriteLine($"Receiving data: {incomingFileSize} bytes");

                MemoryStream receivedData = new MemoryStream();
                byte[] transferBuffer = new byte[8192];
                long bytesRemaining = incomingFileSize;
                
                while (bytesRemaining > 0)
                {
                    int readAmount = (int)Math.Min(transferBuffer.Length, bytesRemaining);
                    int actualRead = dataStream.Read(transferBuffer, 0, readAmount);
                    if (actualRead == 0) break;
                    receivedData.Write(transferBuffer, 0, actualRead);
                    bytesRemaining -= actualRead;
                }

                MemoryStream compressedOutput = new MemoryStream();
                GZipStream compressionStream = new GZipStream(compressedOutput, CompressionMode.Compress, true);
                receivedData.Position = 0;
                receivedData.CopyTo(compressionStream);
                compressionStream.Close();

                byte[] compressedResult = compressedOutput.ToArray();
                long compressedLength = compressedResult.Length;

                Console.WriteLine($"Compression complete. Output size: {compressedLength} bytes");
                Console.WriteLine("Sending compressed data back to client");

                byte[] sizeHeader = BitConverter.GetBytes(compressedLength);
                dataStream.Write(sizeHeader, 0, 8);
                dataStream.Write(compressedResult, 0, compressedResult.Length);

                Console.WriteLine("Request finished successfully");
            }
            catch (Exception error)
            {
                Console.WriteLine($"Error processing client: {error.Message}");
            }
            finally
            {
                dataStream.Close();
                clientSocket.Close();
            }
        }

        static byte[] ReadCompleteData(NetworkStream netStream, int requiredBytes)
        {
            byte[] dataBuffer = new byte[requiredBytes];
            int totalRead = 0;
            
            while (totalRead < requiredBytes)
            {
                int chunkRead = netStream.Read(dataBuffer, totalRead, requiredBytes - totalRead);
                if (chunkRead == 0) throw new EndOfStreamException();
                totalRead += chunkRead;
            }
            
            return dataBuffer;
        }
    }
}
