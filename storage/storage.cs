using System.Runtime.Serialization;

/// <author>Bruno Paiva (a31496@alunos.ipca.pt)</author>
/// <version>0.1</version>
/// <date>2025-12-16</date>
/// <copyright>Copyright (c) 2025</copyright>
namespace Projeto_POO
{
    /// <summary>Armazém que gerencia um conjunto de StorageItems (materiais com quantidade)</summary>
    [DataContract]
    public class Storage : IDescribable
    {
        [DataMember] private string _description = string.Empty;
        [DataMember] private List<StorageItem> _items;


        #region GetSetters

        public string Description
        {
            get => _description;
            set => _description = value;
        }

        public IReadOnlyList<StorageItem> Items  {
            get => _items.AsReadOnly();
            // set não é necessário
        }


        #endregion


        /// <summary>Construtor da Classe Storage</summary>
        /// <param name="d">Nome do armazém</param>
        public Storage(string d)
        {
            _description = d;
            _items = new List<StorageItem>();
        }
        
        #region Stock Functions

        /// <summary>Função para encontrar um item na lista pelo código de material</summary>
        /// <param name="materialCode">Codigo do material</param>
        /// <returns>Retorna o item</returns>
        public StorageItem findItemByCode(int materialCode)
        {
            foreach (StorageItem item in _items)
            {
                if (item.Material.Code == materialCode)
                {
                    return item;
                }
            }
            throw new MaterialNotFoundException($"Material com código {materialCode} não encontrado no storage '{_description}'.");
        }

        /// <summary>Adiciona quantidade de um material ao armazém. Se existir, incrementa; senão, cria novo item.</summary>
        /// <param name="storage">Instância do armazém</param>
        /// <param name="m">Material a adicionar, não pode ser nulo</param>
        /// <param name="q">Quantidade a adicionar, deve ser maior que zero</param>
        /// <exception cref="MaterialNotFoundException">Se o material não existe no armazém.</exception>
        public void addStock(Material m, int q)
        {
            if (m == null) throw new ArgumentNullException(nameof(m));
            if (q <= 0) throw new InvalidQuantityException("Quantidade deve ser maior que zero.");

            int materialCode = m.Code;
            StorageItem? itemExistente = null;


            // se procurar com findItemByCode irá causar exception se nao existir em 1 storage mas no outro
            foreach (StorageItem i in _items)
            {
                if (i.Material.Code == materialCode)
                {
                    itemExistente = i;
                    break;
                }
            }

            if (itemExistente != null)
            {
                itemExistente.Quantity += q;
            }
            else
            {
                StorageItem newItem = new StorageItem(m, q);
                _items.Add(newItem);
            }
        }


        /// <summary>Remove quantidade de um material do armazém.</summary>
        /// <param name="storage">Instância do armazém</param>
        /// <param name="m">Material a adicionar, não pode ser nulo</param>
        /// <param name="q">Quantidade a adicionar, deve ser maior que zero</param>
        /// <exception cref="InvalidQuantityException">Se a quantidade for menor ou igual a zero</exception>
        /// <exception cref="MaterialNotFoundException">Se o material não existe no armazém</exception>
        /// <exception cref="InsufficientStockException">Se o stock disponível é menor que o solicitado</exception>
        public void removeStock(Material m, int q)
        {
            if (m == null) throw new ArgumentNullException(nameof(m));
            if (q <= 0) throw new InvalidQuantityException("Quantidade deve ser maior que zero.");

            int materialCode = m.Code;
            
            try 
            {
                StorageItem item = findItemByCode(materialCode);
                int currentQuantity = item.Quantity;

                if (currentQuantity < q) throw new InvalidQuantityException($"Stock insuficiente para o material {materialCode}. Disponível: {currentQuantity}, pedido: {q}.");

                int newQuantity = currentQuantity - q;
                
                if (newQuantity == 0)
                {
                    _items.Remove(item);
                }
                else
                {
                    item.Quantity = newQuantity;
                }
            }
            catch (MaterialNotFoundException)
            {
                throw new MaterialNotFoundException($"Material com código {materialCode} não encontrado no storage.");
            }
        }

        #endregion
    }
}