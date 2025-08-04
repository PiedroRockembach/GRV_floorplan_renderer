using System.Collections;
using System.Collections.Generic;
using System.Net;
using System;
using System.Net.Sockets;
using UnityEngine;

public class ServerManager : MonoBehaviour
{
    public static TcpListener tcpListener;
    public static int MaxPlayers  = 10;
    public static Dictionary<int, Client> clients = new ();
    void Start()
    {
     InitializeServer();
        
    }
    private void InitializeServer()
    {
        InitilizeServerData();
        Debug.Log("iniciando servidor");
        IPAddress ip = IPAddress.Parse("127.0.0.1");
        tcpListener = new TcpListener(ip, 8001);
        tcpListener.Start();
        tcpListener.BeginAcceptTcpClient(new AsyncCallback(TCPConnectCallback), null);
        Debug.Log("Server iniciado");
    }

    private static void TCPConnectCallback(IAsyncResult _result) { 
        TcpClient _client = tcpListener.EndAcceptTcpClient(_result);
        tcpListener.BeginAcceptTcpClient(new AsyncCallback(TCPConnectCallback), null);
        for (int i = 1; i <= MaxPlayers; i++)
        {
            if (clients[i].tcp.socket == null)
            {
                clients[i].tcp.socket.Connect(_client);
                return;
            }

        }

    }

    private static void InitilizeServerData ()
    {
        for (int i = 1; i <= MaxPlayers; i++)
        {
            clients.Add(i, new Client(i));
        }
    }
}
