
using UnityEngine;
using System.Net;
using System.Net.Sockets;
using System.Text;

public class UDPServer : MonoBehaviour
{
    private UdpClient servidor;
    private IPEndPoint clienteRemoto;

    public int porta = 7777;

    void Start()
    {
        try
        {
            servidor = new UdpClient(porta);

            Debug.Log("Servidor UDP iniciado!");
            Debug.Log("Aguardando clientes...");
        }
        catch (System.Exception e)
        {
            Debug.LogError("Erro ao iniciar servidor: " + e.Message);
        }
    }

    void Update()
    {
        if (servidor == null)
            return;

        while (servidor.Available > 0)
        {
            clienteRemoto = new IPEndPoint(
                IPAddress.Any, 0
            );

            byte[] dados = servidor.Receive(
                ref clienteRemoto
            );

            string mensagem = Encoding.UTF8.GetString(dados);

            Debug.Log("Mensagem recebida: " + mensagem);
            Debug.Log("IP do cliente: " + clienteRemoto.Address);
        }
    }

    void OnDestroy()
    {
        if (servidor != null)
        {
            servidor.Close();
            servidor = null;
        }
    }
}
