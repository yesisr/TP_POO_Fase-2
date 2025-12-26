using System.Runtime.Serialization;

/// <author>Bruno Paiva (a31496@alunos.ipca.pt)</author>
/// <version>0.1</version>
/// <date>2025-12-17</date>
/// <copyright>Copyright (c) 2025</copyright>

namespace Projeto_POO
{
    /// <summary>Obra de construção civil: agregador central de todas as classes da aplicação</summary>
    [DataContract]
    public class ConstructionWork : IDescribable, ICostable
    {
        [DataMember] private string _description = string.Empty;
        [DataMember] private string _address = string.Empty;
        [DataMember] private decimal _estimatedCost;
        [DataMember] private DateTime? _startDate;
        [DataMember] private DateTime? _endDate;


        #region GetSetters

        /// <summary>GetSet para a descrição(nome) da obra</summary>
        /// <returns>Descrição da obra</returns>
        public string Description
        {
            get => _description;
            set => _description = value;
        }

        /// <summary>GetSet para a morada da obra</summary>
        /// <returns>Morada/localização</returns>
        public string Address
        {
            get => _address;
            set => _address = value;
        }

        /// <summary>GetSet para o orçamento estimado</summary>
        /// <returns>Valor estimado em euros</returns>
        public decimal Cost
        {
            get => _estimatedCost;
            set => _estimatedCost = value;
        } 
        
        /// <summary>GetSet para a data de início</summary>
        /// <returns>Data de início</returns>
        public DateTime? StartDate
        {
            get => _startDate;
            set => _startDate = value;
        }

        /// <summary>GetSet para a data de terminação</summary>
        /// <returns>Data de terminação</returns>
        public DateTime? EndDate
        {
            get => _endDate;
            set => _endDate = value;
        }


        #endregion


        #region Lists

        /// <summary>Lista de armazéns da obra</summary>
        [DataMember] private List<Storage> _storageList = new();

        /// <summary>Lista de mão de obra</summary>
        [DataMember] private List<Labor> _laborList = new();

        /// <summary>Lista de veículos disponíveis</summary>
        [DataMember] private List<Vehicle> _vehicleList = new();

        /// <summary>Lista de utilizações de veículos</summary>
       [DataMember] private List<VehicleUsage> _vehicleUsageList = new();

        /// <summary>Lista de orçamentos</summary>
        [DataMember] private List<Budget> _budgetList = new();


        #endregion


        /// <summary>Construtor da classe ConstructionWork</summary>
        /// <param name="n">Nome da obra</param>
        /// <param name="a">Endereço da obra</param>
        /// <param name="c">Orçamento estimado em euros</param>
        public ConstructionWork(string n, string a, decimal c)
        {
            _description = n;
            _address = a;
            _estimatedCost = c;
        }


        #region Storage

        /// <summary>Adiciona um novo armazém à obra</summary>
        /// <returns>True = tudo bem</returns>
        public bool addStorage(Storage storage)
        {
            _storageList.Add(storage);
            return true;
        }

        /// <summary>Obtém um armazém pelo seu nome</summary>
        /// <param name="name">Nome do armazém</param>
        /// <exception cref="StorageNotFoundException">Se o armazém não for encontrado</exception>
        /// <returns>Instância do Storage</returns>
        public Storage getStorage(string name)
        {
            foreach (Storage s in _storageList)
            {
                string sName = s.Description;
                if (sName == name)
                {
                    return s;
                }
            }
            throw new StorageNotFoundException($"Storage '{name}' não encontrado.");
        }

        #endregion

        #region Stock

        /// <summary>Adiciona material a um armazém da obra</summary>
        /// <param name="storageName">Nome do armazém de destino</param>
        /// <param name="material">Material a adicionar</param>
        /// <param name="quantity">Quantidade em unidades</param>
        /// <returns>True se adicionado com sucesso</returns>
        /// <exception cref="InvalidQuantityException">Se a quantidade for inválida</exception>
        /// <exception cref="MaterialNotFoundException">Se o material for nulo</exception>
        public bool addMaterialToStorage(string storageName, Material material, int quantity)
        {
            Storage storage = getStorage(storageName);

            if (quantity < 1) throw new InvalidQuantityException("Quantidade do material deve ser maior que zero");
            if (material == null) throw new MaterialNotFoundException("O material é nulo");

            storage.addStock(material, quantity);
            return true;
        }

        /// <summary>Remove material de um armazém da obra</summary>
        /// <param name="storageName">Nome do armazém</param>
        /// <param name="material">Código do material a remover</param>
        /// <param name="quantity">Quantidade a remover em unidades</param>
        /// <returns>True se removido com sucesso</returns>
        /// <exception cref="MaterialNotFoundException">Se o armazém não for encontrado</exception>
        /// <exception cref="InsufficientStockException">Se não houver quantidade suficiente</exception>
        public bool removeMaterialFromStorage(string storageName, Material material, int quantity)
        {
            Storage storage = getStorage(storageName);
            storage.removeStock(material, quantity);
            return true;
        }

        /// <summary>Obtém a quantidade total de um material em todos os armazéns</summary>
        /// <param name="materialCode">Código do material</param>
        /// <returns>Quantidade total em unidades</returns>
        public int getStockQuantity(int materialCode)
        {
            int total = 0;
            foreach (Storage s in _storageList)
            {
                StorageItem item = s.findItemByCode(materialCode);
                total +=  item.Quantity;
            }
            return total;
        }

        /// <summary>Verifica materiais com stock baixo</summary>
        /// <param name="threshold">Quantidade mínima</param>
        /// <returns>Lista de materiais com stock abaixo do limite</returns>
        public List<StorageItem> getLowStockMaterials(int threshold)
        {
            List<StorageItem> lowStockItems = new();

            foreach (Storage s in _storageList)
            {
                IReadOnlyList<StorageItem> itemList = s.Items;
                foreach (StorageItem i in itemList)
                {
                    if (i.Quantity <= threshold)
                    {
                        lowStockItems.Add(i);
                    }
                }
            }
            return lowStockItems;
        }

        #endregion


        #region Vehicles

        /// <summary>Registra um novo veículo na obra.</summary>
        /// <param name="vehicle">Veículo a registar. Não pode ser nulo</param>
        /// <returns>True se registado com sucesso</returns>
        /// <exception cref="System.ArgumentNullException">Se o veículo for nulo</exception>
        /// <exception cref="System.InvalidOperationException">Se um veículo com a mesma matrícula já existe</exception>
        public bool registerVehicle(Vehicle vehicle)
        {
            if (vehicle == null) throw new VehicleNotFoundException("Veículo é nulo");

            bool exists = false;
            foreach (Vehicle v in _vehicleList)
            {
                if (v.Plate == vehicle.Plate)
                {
                    exists = true;
                    break; // encontrou o veiculo
                }
            }

            if (exists)
            {
                return false;
                throw new VehicleExistsException($"Veículo com matrícula '{vehicle.Plate}' já existe.");
                
            }
            else
            {
                _vehicleList.Add(vehicle);
                return true;
            }
        }

        /// <summary>Registra uma utilização de veículo na obra.</summary>
        /// <param name="plate">Matrícula do veículo a utilizar.</param>
        /// <param name="hours">Número de horas de utilização.</param>
        /// <returns>True se adicionado com sucesso</returns>
        /// <exception cref="System.InvalidOperationException">Se o veículo com a matrícula não for encontrado.</exception>
        /// <exception cref="InvalidQuantityException">Se as horas forem inválidas (≤ 0).</exception>
        public bool addVehicleUsage(string plate, decimal hours)
        {
            if (hours <= 0) throw new InvalidQuantityException("Horas devem ser maiores que zero.");

            Vehicle? vehicle = null;

            foreach (Vehicle v in _vehicleList)
            {
                if (v.Plate == plate)
                {
                    vehicle = v;
                    break;
                }
            }

            if (vehicle == null)
            {
                return false;
                throw new VehicleNotFoundException($"Veículo '{plate}' não encontrado.");
            } 
            else
            {
                _vehicleUsageList.Add(new VehicleUsage(vehicle, hours));
                return true;
            }
        }

        /// <summary>Calcula o tempo médio de utilização de veículos</summary>
        /// <returns>Tempo médio</returns>
        public decimal getAverageVehicleUsage()
        {
            if (_vehicleUsageList.Count == 0) return 0;
            
            decimal total = 0;
            foreach (VehicleUsage vu in _vehicleUsageList)
            {
                total += vu.Hours;
            }
            
            return total / _vehicleUsageList.Count;
        }



        #endregion


        #region Labor

        
        /// <summary>Adiciona mão de obra à obra</summary>
        /// <param name="labor">Mão de obra a adicionar. Não pode ser nula</param>
        /// <returns>True se foi adicionado</returns>
        public bool addLabor(Labor labor)
        {
            if (labor != null)
            {
                _laborList.Add(labor);
                return true;
            } 
            return false;
        }

        /// <summary>Calcula custo médio por trabalhador</summary>
        /// <returns>Custo médio em euros</returns>
        public decimal getAverageLaborCost()
        {
            if (_laborList.Count == 0) return 0;
            
            decimal total = 0;
            foreach (Labor l in _laborList)
            {
                total += l.Cost;
            }
            
            return total / _laborList.Count;
        }

        #endregion 
 
        #region Budget

        /// <summary>Adiciona um orçamento à obra.</summary>
        /// <param name="budget">Orçamento a adicionar. Não pode ser nulo.</param>
        /// <returns>True se foi adicionado</returns>
        public bool addBudget(Budget budget)
        {
            if (budget != null)
            {
                _budgetList.Add(budget);
                return true;
            }
            return false;
        }


        /// <summary>Calcula a variação orçamental (estimado - realizado)</summary>
        /// <returns>Variação em euros</returns>
        public decimal budgetVariation()
        {
            return _estimatedCost - totalCost();
        }

        #endregion

        #region Sum of Costs


        /// <summary>Custo total dos materiais nos armazéns da obra</summary>
        /// <returns>Custo total em euros</returns>
        public decimal totalCostMaterials()
        {
            decimal total = 0;
            
            foreach (Storage s in _storageList)
            {
                IReadOnlyList<StorageItem> itemList = s.Items;
                foreach (StorageItem i in itemList)
                {
                    total += i.getCost();
                }
            }
            return total;
        }

        /// <summary>Custo total do trabalho da obra</summary>
        /// <returns>Custo total em euros</returns>
        public decimal totalCostLabor()
        {
            decimal total = 0;
            
            foreach (Labor l in _laborList)
            {
                total += l.Cost;
            }
            return total;
        }

        /// <summary>Custo total de cada uso de veículo na obra</summary>
        /// <returns>Custo total em euros</returns>
        public decimal totalCostVehicles()
        {
            decimal total = 0;
            
            foreach (VehicleUsage v in _vehicleUsageList)
            {
                total += v.getTotalCost();
            }
            return total;
        }

        /// <summary>Custo total da obra</summary>
        /// <returns>Custo total em euros</returns>
        public decimal totalCost()
        {
            decimal totalCost = totalCostMaterials() + totalCostLabor() + totalCostVehicles();
            return totalCost;
        }


        #endregion
    
        #region Binary


        /// <summary>Método de carregar os dados da obra em ficheiro bin</summary>
        /// <param name="fileName">Nome do ficheiro</param>
        /// <returns>Classe dos dados da obra</returns>
        public static ConstructionWork? loadWork(string fileName)
        {
            return BinaryManager.loadFromBinaryFile<ConstructionWork>(fileName);
        }

        /// <summary>Método de gravar os dados da obra em ficheiro bin</summary>
        /// <param name="fileName">Nome do ficheiro</param>
        /// <returns>true = salvou com sucesso</returns>
        public bool saveWork(string fileName)
        {
            return BinaryManager.saveToBinaryFile<ConstructionWork>(this, fileName);
        }


        #endregion

        #region Data Access

        /// <summary>Retorna a lista de armazéns (sem imprimir no ecrã)</summary>
        public IReadOnlyList<Storage> getStorageList() => _storageList.AsReadOnly();

        /// <summary>Retorna a lista de mão de obra</summary>
        public IReadOnlyList<Labor> getLaborList() => _laborList.AsReadOnly();

        /// <summary>Retorna a lista de utilizações de veículos</summary>
        public IReadOnlyList<VehicleUsage> getVehicleUsageList() => _vehicleUsageList.AsReadOnly();
        
        /// <summary>Gera o relatório de custos estruturado</summary>
        public string getReportContent()
        {
            var report = new System.Text.StringBuilder();
            report.AppendLine("\n===============================");
            report.AppendLine($"RELATÓRIO: {this.Description}");
            report.AppendLine($"Local: {this.Address}");
            report.AppendLine("-------------------------------");
            report.AppendLine($"Custos Materiais:  {this.totalCostMaterials():C}");
            report.AppendLine($"Custos Mão de Obra: {this.totalCostLabor():C}");
            report.AppendLine($"Custos Veículos:    {this.totalCostVehicles():C}");
            report.AppendLine("-------------------------------");
            report.AppendLine($"CUSTO TOTAL REAL:  {this.totalCost():C}");
            report.AppendLine($"ORÇAMENTO PREVISTO: {this.Cost:C}");
            report.AppendLine($"VARIAÇÃO:           {this.budgetVariation():C}");
            report.AppendLine("===============================");
            return report.ToString();
        }
    
        #endregion
    
    
    }
}