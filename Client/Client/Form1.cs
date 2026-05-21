using System;
using System.IO;
using System.Net.Sockets;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Client
{
    public partial class Form1 : Form
    {
        private const string ServerAddress = "127.0.0.1";
        private const int ServerPort = 5000;

        public Form1()
        {
            InitializeComponent();
        }

        private void browse_Click(object sender, EventArgs e)
        {
            OpenFileDialog fileDialog = new OpenFileDialog();
            fileDialog.Title = "Choose file to process";
            
            if (fileDialog.ShowDialog() == DialogResult.OK)
            {
                textBox1.Text = fileDialog.FileName;
                status.Text = "File selected";
            }
            
            fileDialog.Dispose();
        }

        private async void compress_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBox1.Text) || !File.Exists(textBox1.Text))
            {
                MessageBox.Show("Please choose a valid file first", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SaveFileDialog saveDialog = new SaveFileDialog();
            saveDialog.Title = "Save processed file";
            saveDialog.Filter = "GZip files (*.gz)|*.gz|All files (*.*)|*.*";
            saveDialog.FileName = Path.GetFileNameWithoutExtension(textBox1.Text) + "_processed.gz";

            if (saveDialog.ShowDialog() == DialogResult.OK)
            {
                string outputPath = saveDialog.FileName;
                string inputPath = textBox1.Text;
                
                compress.Enabled = false;
                status.Text = "Connecting to server...";
                
                bool operationResult = await Task.Run(() => TransferFile(inputPath, outputPath));
                
                if (operationResult)
                {
                    status.Text = "Operation completed";
                    MessageBox.Show("File has been processed successfully", "Done", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    status.Text = "Operation failed";
                }
                
                compress.Enabled = true;
            }
            
            saveDialog.Dispose();
        }

        private bool TransferFile(string sourcePath, string destinationPath)
        {
            try
            {
                TcpClient connection = new TcpClient(ServerAddress, ServerPort);
                NetworkStream netStream = connection.GetStream();
                
                FileInfo fileInfo = new FileInfo(sourcePath);
                long originalSize = fileInfo.Length;
                byte[] sizeData = BitConverter.GetBytes(originalSize);
                netStream.Write(sizeData, 0, 8);

                FileStream inputFile = new FileStream(sourcePath, FileMode.Open, FileAccess.Read);
                inputFile.CopyTo(netStream);
                inputFile.Close();

                byte[] responseSize = ReadFullData(netStream, 8);
                long compressedLength = BitConverter.ToInt64(responseSize, 0);
                
                FileStream outputFile = new FileStream(destinationPath, FileMode.Create, FileAccess.Write);
                byte[] dataBuffer = new byte[8192];
                long bytesLeft = compressedLength;
                
                while (bytesLeft > 0)
                {
                    int chunkSize = (int)Math.Min(dataBuffer.Length, bytesLeft);
                    int bytesRead = netStream.Read(dataBuffer, 0, chunkSize);
                    if (bytesRead == 0) break;
                    outputFile.Write(dataBuffer, 0, bytesRead);
                    bytesLeft -= bytesRead;
                }
                
                outputFile.Close();
                netStream.Close();
                connection.Close();
                
                return true;
            }
            catch (Exception error)
            {
                MessageBox.Show($"Network error: {error.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private byte[] ReadFullData(NetworkStream stream, int bytesToRead)
        {
            byte[] resultBuffer = new byte[bytesToRead];
            int currentPosition = 0;
            
            while (currentPosition < bytesToRead)
            {
                int readCount = stream.Read(resultBuffer, currentPosition, bytesToRead - currentPosition);
                if (readCount == 0) throw new EndOfStreamException();
                currentPosition += readCount;
            }
            
            return resultBuffer;
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
        }
    }
}
