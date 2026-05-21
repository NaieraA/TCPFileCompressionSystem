# TCP File Compression System

A client-server file compression application built using C# and .NET Framework.  
The system allows users to send files from a Windows Forms client to a server, where the files are compressed using the GZip algorithm and returned back to the client.

---

## Features

- TCP client-server communication
- Multi-threaded server handling multiple clients
- File compression using GZip
- Windows Forms graphical interface
- Async operations for responsive UI
- Save compressed files locally
- Network-based file transfer

---

## Technologies Used

- C#
- .NET Framework 4.7.2
- Windows Forms
- TCP Sockets
- GZipStream Compression
- Multithreading
- Async/Await
- Visual Studio 2022

---

## System Architecture

### Server
- Uses `TcpListener`
- Handles incoming client connections
- Compresses received files
- Sends compressed data back to clients
- Supports multiple clients using threads

### Client
- Windows Forms application
- Selects and uploads files
- Receives compressed files
- Saves `.gz` compressed output locally

---

## How It Works

1. Start the server application
2. Open the client application
3. Select a file from the client UI
4. Client sends the file to the server
5. Server compresses the file using GZip
6. Compressed file is sent back to the client
7. Client saves the compressed file locally

---

## Future Improvements

- File decompression support
- Encryption for secure transfer
- Progress bars for uploads
- Drag-and-drop file upload
- Better error handling
- User authentication

---

## Author

Naiera Ahmed