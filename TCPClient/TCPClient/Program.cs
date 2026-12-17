using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace TCPClient
{
    internal class Program
    {
        static void Main(string[] args)
        {
            const string ip = "127.0.0.1";
            const int port = 8080;
            IPEndPoint endpoint = new IPEndPoint(IPAddress.Parse(ip), port);
            Socket sock = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            string message = Console.ReadLine();
            var data = Encoding.UTF8.GetBytes(message);
            sock.Connect(endpoint);
            
            sock.Send(data);

            byte[] buffer = new byte[256];
            int size = 0;
            StringBuilder sb = new StringBuilder();

            do
            {
                size = sock.Receive(buffer);
                sb.Append(Encoding.UTF8.GetString(buffer));
            }

            while (sock.Available > 0);

            Console.WriteLine($"Ответ от сервера: {sb}");


            sock.Shutdown(SocketShutdown.Both);
            sock.Close();
        }
    }
}
