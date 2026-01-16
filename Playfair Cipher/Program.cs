using System;
using System.Text;

namespace Playfair_Cipher
{
    internal class Program
    {
        class PlayfairCipher
        {
            private static char[,] matrix = new char[5, 5];
            private const string Alphabet = "ABCDEFGHIKLMNOPQRSTUVWXYZ";

            public static void BuildMatrix(string key)
            {
                StringBuilder k = new StringBuilder();
                string upperKey = key.ToUpper();

                foreach (char c in upperKey)
                {
                    char ch = c;

                    if (ch == 'J')
                        ch = 'I';

                    if (ch >= 'A' && ch <= 'Z')
                    {
                        if (k.ToString().IndexOf(ch) == -1)
                        {
                            k.Append(ch);
                        }
                    }
                }


                foreach (char c in Alphabet)
                {
                    if (k.ToString().IndexOf(c) == -1)
                    {
                        k.Append(c);
                    }
                }


                int index = 0;
                for (int i = 0; i < 5; i++)
                {
                    for (int j = 0; j < 5; j++)
                    {
                        matrix[i, j] = k[index];
                        index++;
                    }
                }
            }


            public static void FindPosition(char letter, out int row, out int col)
            {
                if (letter == 'J')
                    letter = 'I';

                for (int i = 0; i < 5; i++)
                {
                    for (int j = 0; j < 5; j++)
                    {
                        if (matrix[i, j] == letter)
                        {
                            row = i;
                            col = j;
                            return;
                        }
                    }
                }

                row = -1;
                col = -1;
            }


            public static string PrepareText(string text)
            {
                StringBuilder lettersOnly = new StringBuilder();


                foreach (char c in text.ToUpper())
                {
                    if (c >= 'A' && c <= 'Z')
                    {
                        char ch = c;
                        if (ch == 'J')
                            ch = 'I';

                        lettersOnly.Append(ch);
                    }
                }


                StringBuilder result = new StringBuilder();
                int i = 0;

                while (i < lettersOnly.Length)
                {
                    char first = lettersOnly[i];
                    char second = 'X';

                    if (i + 1 < lettersOnly.Length)
                    {
                        second = lettersOnly[i + 1];

                        if (first == second)
                        {
                
                            second = 'X';
                            i += 1;
                        }
                        else
                        {
                            i += 2;
                        }
                    }
                    else
                    {

                        second = 'X';
                        i += 1;
                    }

                    result.Append(first);
                    result.Append(second);
                }

                return result.ToString();
            }


            public static string Encrypt(string plainText, string key)
            {
                BuildMatrix(key);

                string prepared = PrepareText(plainText);
                StringBuilder result = new StringBuilder();

                for (int i = 0; i < prepared.Length; i += 2)
                {
                    char a = prepared[i];
                    char b = prepared[i + 1];

                    int r1, c1, r2, c2;
                    FindPosition(a, out r1, out c1);
                    FindPosition(b, out r2, out c2);

                    if (r1 == r2)
                    {
                    
                        int c1n = (c1 + 1) % 5;
                        int c2n = (c2 + 1) % 5;
                        result.Append(matrix[r1, c1n]);
                        result.Append(matrix[r2, c2n]);
                    }
                    else if (c1 == c2)
                    {

                        int r1n = (r1 + 1) % 5;
                        int r2n = (r2 + 1) % 5;
                        result.Append(matrix[r1n, c1]);
                        result.Append(matrix[r2n, c2]);
                    }
                    else
                    {

                        result.Append(matrix[r1, c2]);
                        result.Append(matrix[r2, c1]);
                    }
                }

                return result.ToString();
            }


            public static string Decrypt(string cipherText, string key)
            {
                BuildMatrix(key);

                StringBuilder result = new StringBuilder();

                for (int i = 0; i < cipherText.Length; i += 2)
                {
                    char a = Char.ToUpper(cipherText[i]);
                    char b = Char.ToUpper(cipherText[i + 1]);

                    int r1, c1, r2, c2;
                    FindPosition(a, out r1, out c1);
                    FindPosition(b, out r2, out c2);

                    if (r1 == r2)
                    {
       
                        int c1n = (c1 + 4) % 5;
                        int c2n = (c2 + 4) % 5;
                        result.Append(matrix[r1, c1n]);
                        result.Append(matrix[r2, c2n]);
                    }
                    else if (c1 == c2)
                    {
  
                        int r1n = (r1 + 4) % 5;
                        int r2n = (r2 + 4) % 5;
                        result.Append(matrix[r1n, c1]);
                        result.Append(matrix[r2n, c2]);
                    }
                    else
                    {
           
                        result.Append(matrix[r1, c2]);
                        result.Append(matrix[r2, c1]);
                    }
                }

                return result.ToString();
            }
        }

        static void Main()
        {
            Console.Write("Playfair key: ");
            string key = Console.ReadLine();

            Console.Write("Plaintext: ");
            string plainText = Console.ReadLine();

            Console.WriteLine();

            string cipherText = PlayfairCipher.Encrypt(plainText, key);
            Console.WriteLine("Ciphertext (Playfair):");
            Console.WriteLine(cipherText);

            Console.WriteLine();

            string decrypted = PlayfairCipher.Decrypt(cipherText, key);
            Console.WriteLine("Decrypted (Playfair):");
            Console.WriteLine(decrypted);
        }
    }
}
