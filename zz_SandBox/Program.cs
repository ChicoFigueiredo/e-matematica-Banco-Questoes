// See https://aka.ms/new-console-template for more information
using KnowChico.Controls;
using System.Windows.Threading;
using System.Windows;


class Program
{
    [STAThread]
    static void Main(string[] args)
    {
        Console.WriteLine("Hello, World!");
        winInsertImages wi = new();
        wi.ShowDialog();
    }
}

