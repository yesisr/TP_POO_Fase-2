using System.Runtime.Serialization;

/// <author>Bruno Paiva (a31496@alunos.ipca.pt)</author>
/// <version>0.1</version>
/// <date>2025-12-16</date>
/// <copyright>Copyright (c) 2025</copyright>

namespace Projeto_POO
{
    /// <summary>Item de stock: combina Material com quantidade e calcula custo total</summary>
    [DataContract]
    public class StorageItem : IStorable
    {
        [DataMember] private Material _material;
        [DataMember] private int _quantity;


        #region GetSetters

        
        public Material Material
        {
            get => _material;
            set => _material = value;
        }

        public int Quantity
        {
            get => _quantity;
            set => _quantity = value;
        }


        #endregion


        /// <summary>Construtor da Classe StorageItem</summary>
        /// <param name="m">Material do item</param>
        /// <param name="q">Quantidade em unidades</param>
        public StorageItem(Material m, int q)
        {
            _material = m;
            _quantity = q;
        }

        /// <summary>Método para o custo total (quantidade × preço unitário)</summary>
        /// <returns>Custo total em euros</returns>
        public decimal getCost()
        {
            if (_material != null)
            {
                return _material.Cost * _quantity;
            } 
            else
            {
                return 0M; // 0.0
            }
        }
    }
}