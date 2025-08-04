using System;
using System.Collections;
using System.Collections.Generic;
using System.Net.Sockets;
using UnityEngine;

public class Client : MonoBehaviour
{
    private static int dataBufferSize = 4096;
    public int id;
    public TCP tcp;

    public Client(int _clientId) { 
        id = _clientId;
        tcp = new TCP(id);
    
    }
    public class TCP
    {
        public TcpClient socket;
        private  NetworkStream stream;
        private byte[] recieveBuffer ;
        private readonly int id;

        public TCP(int _id) { 
            this.id = _id;
        }
        
        public void Connect(TcpClient _socket)
        {
            socket = _socket;
            socket.ReceiveBufferSize = dataBufferSize;
            socket.SendBufferSize = dataBufferSize;

            stream = socket.GetStream();
            recieveBuffer = new byte[dataBufferSize];

            stream.BeginRead(recieveBuffer, 0, dataBufferSize, RecieveCallback, null);
        }
        
        private void RecieveCallback(IAsyncResult _result) 
        {
            try
            {
                int _byteLength = stream.EndRead(_result);
                if (_byteLength <= 0)
                {
                    return;
                }
                byte[] _data = new byte[_byteLength];
                Array.Copy(recieveBuffer, _data, _byteLength);
                stream.BeginRead(recieveBuffer, 0, dataBufferSize, RecieveCallback, null);
            } catch (Exception e)
            {
                Debug.Log(e.Message); return;
            }
        }

    }

}
