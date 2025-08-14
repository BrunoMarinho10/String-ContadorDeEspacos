class Program
{
    static int ContaEspacos(string str)
    {
        int cont;
        int i;

        i = 0;
        cont = 0;

        while (i < str.Length)
        {
            if (str[i] == ' ')
            {
                cont++;
            }
            i++;
        }
        return cont;
    }
    static void Main(string[] args)
    {
        string str;
        int contador;

        Console.WriteLine("Digite uma string: ");
        str = Console.ReadLine();

        contador = ContaEspacos(str);

        Console.WriteLine("O número de espaços foi: {0}", contador);

        Console.WriteLine("Tecla <Enter> para fechar...");
        Console.ReadKey();
        
    }
}