namespace ESN3
{

    internal class Program
    {

        static string TrasformaFrase(string fra)
        {
            string fMin = fra.ToLower(), fraseMa = fra.ToUpper(), r = "";

            char[] fMinChar = fMin.ToCharArray();
            char[] fMaChar = fraseMa.ToCharArray();

            for (int i = 0; i < fMinChar.Length; i++)
            {
                if (i == 0)
                {
                    fMinChar[i] = fMaChar[i];
                }
                else if (fMinChar[i - 1] == ' ')
                {
                    fMinChar[i] = fMaChar[i];
                }
            }

            for (int i = 0; i < fMinChar.Length; i++)  
            {

                r = r + fMinChar[i];

            }


            return r;

        }
        static void Main(string[] args)
        {
            Console.WriteLine("Es 3");

            string f, fFinale;

            Console.Write("Dimmi una frase: ");
            f = Console.ReadLine();

            Console.WriteLine($"Frase Fiale: {fFinale = TrasformaFrase(f)}");

        }
    }

}
