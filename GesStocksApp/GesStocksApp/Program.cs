using System;
using System.IO;
using System.Threading;
using System.Windows.Forms;
using GesStocksApp.Data;
using GesStocksApp.Models;

namespace GesStocksApp
{
    /// <summary>Classe que arranca a aplicação GesStocks.</summary>
    internal static class Program
    {
        /// <summary>
        /// Ponto de entrada da aplicação: é o primeiro método a ser executado.
        /// </summary>
        [STAThread]
        static void Main()
        {
            SetDatabaseFolder();

            // Rede de segurança (Módulo 17B): o que fazer com as exceções que nenhum try/catch apanhou.
            // Sem isto, uma exceção não tratada fecha o programa (ou mostra a janela de erro do .NET).
            // Com isto, o utilizador vê uma mensagem simples, o erro fica registado e o programa continua.
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += OnUnhandledException;

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());    // abre o formulário principal (menu)
        }

        /// <summary>
        /// É chamado sempre que uma exceção acontece num evento de um formulário (ex.: um Click)
        /// e não é apanhada por nenhum try/catch (Módulo 17B).
        /// </summary>
        /// <remarks>
        /// Isto não substitui o try/catch: serve só para o programa não "rebentar" à frente do utilizador
        /// e para o programador ficar a saber que há um erro por tratar (no ficheiro erros.log).
        /// </remarks>
        private static void OnUnhandledException(object sender, ThreadExceptionEventArgs e)
        {
            ErrorLogger logger = new ErrorLogger();
            logger.Log("Exceção NÃO tratada", e.Exception);

            MessageBox.Show("Ocorreu um erro inesperado e a operação foi cancelada.\n\n" +
                "Detalhe para o programador: " + e.Exception.GetType().Name + " - " + e.Exception.Message + "\n" +
                "(ficou registado em erros.log)",
                "Erro inesperado", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        /// <summary>
        /// Indica ao programa em que pasta está o ficheiro StocksBD.mdf.
        /// </summary>
        /// <remarks>
        /// A connection string (Project > Properties > Settings) usa |DataDirectory|\StocksBD.mdf em vez de um
        /// caminho fixo como C:\Users\...\StocksBD.mdf. Assim o projeto funciona em qualquer computador e em
        /// qualquer pasta, desde que mantenha esta organização:
        ///     ...\GesStocksApp\GesStocksApp\bin\Debug\GesStocksApp.exe   (o programa)
        ///     ...\GesStocksBD\GesStocksBD\StocksBD.mdf                   (a base de dados)
        /// Este método sobe pastas a partir da pasta do .exe até encontrar GesStocksBD\GesStocksBD\StocksBD.mdf.
        /// </remarks>
        private static void SetDatabaseFolder()
        {
            string relativePath = Path.Combine("GesStocksBD", "GesStocksBD");
            DirectoryInfo folder = new DirectoryInfo(AppDomain.CurrentDomain.BaseDirectory);

            while (folder != null)
            {
                string candidatePath = Path.Combine(folder.FullName, relativePath);
                if (File.Exists(Path.Combine(candidatePath, "StocksBD.mdf")))
                {
                    AppDomain.CurrentDomain.SetData("DataDirectory", candidatePath);
                    return;
                }
                folder = folder.Parent;   // sobe uma pasta
            }
            // Se não encontrar, |DataDirectory| fica a ser a pasta do .exe e o teste de ligação avisa o utilizador.
        }
    }
}
