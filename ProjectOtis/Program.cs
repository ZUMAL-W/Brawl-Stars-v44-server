using System;
using ProjectOtis;
using System.Net.Sockets;
using System.Net;
class Program
{
    // TG: @ApkServerBs
    static async Task Main()
    {
        TcpListener server = new TcpListener(IPAddress.Any, 9339);
        server.Start();
        Console.WriteLine($"Server started on {server.LocalEndpoint}. Waiting for connections...");
        while(true){
            TcpClient client = await server.AcceptTcpClientAsync();
            Console.WriteLine($"Client connected: {client.Client.RemoteEndPoint}");
            _ = HandleClientAsync(client);
        }

    }
    static async Task<byte[]?> ReadExactAsync(NetworkStream stream, int length)
    {
        byte[] data = new byte[length];
        int totalRead = 0;
        while (totalRead < length)
        {
            int bytesRead = await stream.ReadAsync(data, totalRead, length - totalRead);
            if (bytesRead == 0)
            {
                return null;
            }
            totalRead += bytesRead;
        }
        return data;
    }
    static async Task SendAsync(NetworkStream stream, PiranhaMessage message)
    {
        ByteStream byteStream = new ByteStream();
        message.Encode(byteStream);
        byte[] data = byteStream.ToArray();
        PacketHeader header = new PacketHeader
        {
            PacketType = message.GetMessageType(),
            PacketLength = data.Length,
            PacketVersion = 0
        };
        ByteStream headerStream = new ByteStream();
        header.Write(headerStream);
        await stream.WriteAsync(headerStream.ToArray(), 0, headerStream.length);
        await stream.WriteAsync(data, 0, data.Length);
    }
    static async Task HandleClientAsync(TcpClient client)
    {
        var endpoint = client.Client.RemoteEndPoint;
        NetworkStream stream = client.GetStream();
        int? ping = null;
        try
        {
            while (true)
        {
            byte[]? headerData = await ReadExactAsync(stream, 7);
            if (headerData == null)
            {
                Console.WriteLine($"Client disconnected: {client.Client.RemoteEndPoint}");
                break;
            }

            PacketHeader header = PacketHeader.Read(new ByteStream(headerData, headerData.Length));
            if (header.PacketLength > 1000000)
            {
                Console.WriteLine($"Packet length too large from {client.Client.RemoteEndPoint}: {header.PacketLength}");
                break;
            }
            byte[]? data = await ReadExactAsync(stream, header.PacketLength);
            if (data == null)
            {
                Console.WriteLine($"Client disconnected: {client.Client.RemoteEndPoint}");
                break;
            }
            PiranhaMessage? message = MessageFactory.Create(header.PacketType);
            if (message == null)
            {
                Console.WriteLine($"Unknown message type: {header.PacketType}");
                continue;
            }
            message.Decode(new ByteStream(data, data.Length));
            if (message is LoginMessage login)
            {
                Console.WriteLine($"AccountId: {login.AccountId}");
                Console.WriteLine($"PassToken: {login.PassToken}");
                Console.WriteLine($"Client: {login.ClientMajor}.{login.ClientMinor}.{login.ClientBuild}");
                LoginOkMessage response = new LoginOkMessage
                {
                    AccountId = 123456789,
                    PassToken = "example_token"
                };
                await SendAsync(stream, response);
                Console.WriteLine($"Sent LoginOkMessage to {client.Client.RemoteEndPoint}");
                await SendAsync(stream, new FriendListMessage());
                Console.WriteLine($"Sent FriendListMessage to {client.Client.RemoteEndPoint}");
                OwnHomeData ownHomeData = new OwnHomeData();
                await SendAsync(stream, ownHomeData);
                Console.WriteLine($"Sent OwnHomeData to {client.Client.RemoteEndPoint}");
            }
            if (message is KeepAliveMessage)
            {
                KeepAliveServerMessage response = new KeepAliveServerMessage();
                await SendAsync(stream, response);
                Console.WriteLine($"Sent KeepAliveServerMessage to ");
            }
            if (message is ProfileRequestMessage)
            {
                await SendAsync(stream, new OwnHomeData());
                Console.WriteLine($"Sent OwnHomeData profile to {client.Client.RemoteEndPoint}");
            }
            if (message is ClientCapabilitiesMessage capabilities)
            {
                ping = capabilities.Ping;
                await SendAsync(stream, new LobbyInfoMessage { Ping = ping });
                Console.WriteLine($"Sent LobbyInfoMessage with ping {ping} ms to ");
            }
            if (message is AnalyticEventMessage or PlayerStatusMessage)
            {
                await SendAsync(stream, new LobbyInfoMessage { Ping = ping });
                Console.WriteLine($"Sent LobbyInfoMessage with ping {ping?.ToString() ?? "unavailable"} to {client.Client.RemoteEndPoint}");
            }
            Console.WriteLine($"Type: {header.PacketType}, Length: {header.PacketLength}, Version: {header.PacketVersion}");
            Console.WriteLine($"Data: {BitConverter.ToString(data)}");
        }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error handling client {client.Client.RemoteEndPoint}: {ex.Message}");
        }
        finally
        {
            stream.Close();
            client.Close();
        }
    }
}
