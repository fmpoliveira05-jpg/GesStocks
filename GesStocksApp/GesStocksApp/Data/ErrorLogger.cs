using System;
using System.IO;

namespace GesStocksApp.Data
{
    /// <summary>
    /// Guarda os erros num ficheiro de texto (erros.log), na pasta do programa (bin\Debug). Módulo 17B.
    /// </summary>
    /// <remarks>
    /// O utilizador vê uma mensagem simples; o programador consulta o ficheiro para saber
    /// exatamente o que aconteceu, quando e onde (tipo da exceção, mensagem e StackTrace).
    /// </remarks>
    class ErrorLogger
    {
        private string _filePath;

        /// <summary>Caminho completo do ficheiro de registo.</summary>
        public string FilePath
        {
            get { return _filePath; }
        }

        /// <summary>O ficheiro fica na pasta onde está o .exe.</summary>
        public ErrorLogger()
        {
            _filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "erros.log");
        }

        /// <summary>
        /// Acrescenta uma exceção ao fim do ficheiro.
        /// </summary>
        /// <param name="source">Onde aconteceu (ex.: "Botão Gravar").</param>
        /// <param name="ex">A exceção apanhada.</param>
        public void Log(string source, Exception ex)
        {
            string text = "==== " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " | " + source + Environment.NewLine +
                           ex.GetType().Name + ": " + ex.Message + Environment.NewLine +
                           ex.StackTrace + Environment.NewLine + Environment.NewLine;
            try
            {
                // AppendAllText cria o ficheiro se não existir e escreve no fim
                File.AppendAllText(_filePath, text);
            }
            catch (IOException)
            {
                // Se não for possível escrever (ficheiro aberto noutro programa, por exemplo),
                // não se faz nada: um erro ao registar um erro não deve parar o programa.
            }
        }
    }
}
