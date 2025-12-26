using System.Runtime.Serialization;

/// <author>Bruno Paiva (a31496@alunos.ipca.pt)</author>
/// <version>0.1</version>
/// <date>2025-12-16</date>
/// <copyright>Copyright (c) 2025</copyright>

namespace Projeto_POO
{
    public class VehicleUsage
    {
        [DataMember] private Vehicle _vehicle;
        [DataMember] private decimal _hours;

        #region GetSetters

        /// <summary>GetSet para o veículo utilizado</summary>
        /// <returns>Instância do veículo</returns>
        public Vehicle Vehicle
        {
            get => _vehicle;
            set => _vehicle = value ?? throw new ArgumentNullException(nameof(value));
        }

        /// <summary>GetSet para as horas de utilização </summary>
        /// <param name="value"> Horas a utilizar. Será arredondado para cima.</param>
        public decimal Hours
        {
            get => _hours;
            set => _hours = Math.Ceiling(value);
        }

        #endregion


        /// <summary> Construtor da Classe VehicleUsage </summary>
        /// <param name="v">Veículo utilizado. Não pode ser nulo.</param>
        /// <param name="h">Horas de utilização (será arredondado para cima).</param>
        public VehicleUsage(Vehicle v, decimal h)
        {
            _vehicle = v;
            _hours = Math.Ceiling(h);
        }

        /// <summary> Método para o custo total do uso do veículo </summary>
        /// <returns> Custo em euros (horas × custo por hora). </returns>
        public decimal getTotalCost()
        {
            if (_vehicle != null)
            {
                return _hours * _vehicle.Cost;
            } 
            else
            {
                return 0M; // 0.0
            }
        }
    }
}