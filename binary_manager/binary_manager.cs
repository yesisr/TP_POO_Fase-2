using System.Runtime.Serialization;

/// <author>Bruno Paiva (a31496@alunos.ipca.pt)</author>
/// <version>0.1</version>
/// <date>2025-12-17</date>
/// <copyright>Copyright (c) 2025</copyright>

namespace Projeto_POO
{
    /// <summary>Classe utilitária para serialização e desserialização binária</summary>
    public class BinaryManager
    {
        /// <summary>Salva um objeto em um ficheiro binário</summary>
        /// <typeparam name="T">Tipo do objeto a ser salvo</typeparam>
        /// <param name="obj">Objeto a ser serializado</param>
        /// <param name="filePath">Caminho completo do arquivo</param>
        public static bool saveToBinaryFile<T>(T obj, string filePath)
        {
            try
            {
                string? directory = Path.GetDirectoryName(filePath);
                if (directory != null)
                {
                    Directory.CreateDirectory(directory);
                    FileStream fs = new FileStream(filePath, FileMode.Create);
                    
                    // usa DataContractSerializer para serialização segura
                    DataContractSerializer serializer = new DataContractSerializer(typeof(T));
                    serializer.WriteObject(fs, obj);
                }
            }
            catch (Exception ex)
            {
                return false;
                throw new IOException($"Erro ao salvar arquivo binário: {ex.Message}", ex);
            }
            return true;
        }

        /// <summary>Carrega um objeto de um arquivo binário</summary>
        /// <typeparam name="T">Tipo do objeto a ser carregado</typeparam>
        /// <param name="filePath">Caminho completo do arquivo</param>
        /// <returns>Objeto desserializado</returns>
        public static T? loadFromBinaryFile<T>(string filePath)
        {
            try
            {
                if (!File.Exists(filePath))
                {
                    return default;
                }

                string? directory = Path.GetDirectoryName(filePath);
                FileStream fs = new FileStream(filePath, FileMode.Open);
                
                DataContractSerializer serializer = new DataContractSerializer(typeof(T));
                
                return (T?)serializer.ReadObject(fs);
            }
            catch (Exception ex)
            {
                // Binary exception
                throw new InvalidOperationException($"Erro ao carregar arquivo binário: {ex.Message}", ex);
            }
        }

        /// <summary>Salva uma lista de objetos em um arquivo binário</summary>
        /// <typeparam name="T">Tipo dos objetos na lista</typeparam>
        /// <param name="list">Lista de objetos a serem salvos</param>
        /// <param name="filePath">Caminho completo do arquivo</param>
        public static bool saveListToBinaryFile<T>(List<T> list, string filePath)
        {
            return saveToBinaryFile(list, filePath);
        }

        /// <summary>Carrega uma lista de objetos de um arquivo binário</summary>
        /// <typeparam name="T">Tipo dos objetos na lista</typeparam>
        /// <param name="filePath">Caminho completo do arquivo</param>
        /// <returns>Lista de objetos desserializada</returns>
        public static List<T>? loadListFromBinaryFile<T>(string filePath)
        {
            return loadFromBinaryFile<List<T>>(filePath);
        }
    }
}