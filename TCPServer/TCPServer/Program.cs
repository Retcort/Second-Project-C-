using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace TCPServer
{
    internal class Program
    {
        static void Main(string[] args)
        {
            const string ip = "127.0.0.1";
            const int port = 8080;
            IPEndPoint endpoint = new IPEndPoint(IPAddress.Parse(ip),port);
            Socket sock = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            sock.Bind(endpoint);
            sock.Listen(2);
            while (true)
            {
                Socket listener = sock.Accept();
                byte[] buffer = new byte[256];
                int size = 0;
                StringBuilder sb = new StringBuilder();

                do
                {
                    size = listener.Receive(buffer);
                    sb.Append(Encoding.UTF8.GetString(buffer, 0, size));
                }

                while (listener.Available>0);

                Console.WriteLine($"Получено сообщение: {sb}");

                listener.Send(Encoding.UTF8.GetBytes("Сообщение получено"));

                listener.Shutdown(SocketShutdown.Both);
                listener.Close();
            }
        }
    }
}
