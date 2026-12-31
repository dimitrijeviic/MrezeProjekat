using System;
using System.Net.Sockets;

namespace Zajednicko
{
   
    
    public static class TcpPoruke
    {
        public const int Port = 15001;

        // Šalje objekat: prvo 4 bajta dužine, pa sam objekat.
        public static void Posalji(Socket socket, object objekat)
        {
            byte[] podaci = Serijalizacija.UBajtove(objekat);
            byte[] duzina = BitConverter.GetBytes(podaci.Length);

            PosaljiBajtove(socket, duzina);
            PosaljiBajtove(socket, podaci);
        }

        // Prima jedan objekat. Vraća null ako je druga strana zatvorila vezu.
        public static T Primi<T>(Socket socket) where T : class
        {
            byte[] duzina = PrimiBajtove(socket, 4);
            if (duzina == null)
            {
                return null;
            }

            byte[] podaci = PrimiBajtove(socket, BitConverter.ToInt32(duzina, 0));
            if (podaci == null)
            {
                return null;
            }

            return Serijalizacija.IzBajtova<T>(podaci);
        }

        // Send može da pošalje manje bajtova nego što treba, pa se ponavlja do kraja.
        private static void PosaljiBajtove(Socket socket, byte[] podaci)
        {
            int poslato = 0;
            while (poslato < podaci.Length)
            {
                socket.Poll(-1, SelectMode.SelectWrite);
                int bytesSent = socket.Send(podaci, poslato, podaci.Length - poslato, SocketFlags.None);
                poslato += bytesSent;
            }
        }

        // Receive može da primi samo deo poruke, pa se ponavlja dok ne stigne sve.
        private static byte[] PrimiBajtove(Socket socket, int broj)
        {
            byte[] buffer = new byte[broj];
            int primljeno = 0;
            while (primljeno < broj)
            {
                socket.Poll(-1, SelectMode.SelectRead);
                int bytesReceived = socket.Receive(buffer, primljeno, broj - primljeno, SocketFlags.None);
                if (bytesReceived == 0)
                {
                    return null;       
                }
                primljeno += bytesReceived;
            }
            return buffer;
        }
    }
}