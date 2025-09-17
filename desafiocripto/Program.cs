using System;
using System.Text;

namespace RC4Cripto
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Digite o texto a ser criptografado: ");
            string original = Console.ReadLine();

            Console.Write("Digite a chave: ");
            string chave = Console.ReadLine();

            // criptografar
            byte[] criptografado = Criptografia(Encoding.UTF8.GetBytes(original), chave);
            Console.WriteLine("Texto criptografado (em base64): " + Convert.ToBase64String(criptografado));

            // descriptografar
            byte[] descripto = Criptografia(criptografado, chave); 
            // mesma função para descriptografar
            
            Console.WriteLine("Texto descriptografado: " + Encoding.UTF8.GetString(descripto));

            Console.ReadKey();
        }

        static byte[] Criptografia(byte[] dados, string chave)
        {
            // inicialização do array S (estado)
            int[] S = new int[256];
            for (int i = 0; i < 256; i++)
            {
                S[i] = i;
            }

            // Key-Scheduling Algorithm (KSA)
            int j = 0;
            for (int i = 0; i < 256; i++)
            {
                j = (j + S[i] + chave[i % chave.Length]) % 256;

                // trocar valores S[i] e S[j]
                int temp = S[i];
                S[i] = S[j];
                S[j] = temp;
            }

            // Pseudo-Random Generation Algorithm (PRGA) e combinação com os dados
            int x = 0, y = 0;
            byte[] resultado = new byte[dados.Length];
            for (int i = 0; i < dados.Length; i++)
            {
                x = (x + 1) % 256;
                y = (y + S[x]) % 256;

                // S[x] e S[y]
                int temp = S[x];
                S[x] = S[y];
                S[y] = temp;

                int byteDoFluxo = S[(S[x] + S[y]) % 256];
                resultado[i] = (byte)(dados[i] ^ byteDoFluxo);
            }

            return resultado;
        }
    }
}