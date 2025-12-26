using Xunit;
using Projeto_POO; 
using System;

/// <author>Bruno Paiva (a31496@alunos.ipca.pt)</author>
/// <version>0.1</version>
/// <date>2025-12-26</date>
/// <copyright>Copyright (c) 2025</copyright>

namespace Projeto_POO.Tests
{
    public class ConstructionTests
    {
        // TESTE 1: Verifica se o arredondamento de horas do Veículo funciona (Math.Ceiling)
        [Fact]
        public void VehicleUsage_ShouldRoundHoursUp()
        {
            
            Vehicle v = new Vehicle("Trator", "Modelo X", "AA-00-00", 100m); // 100 euros/hora
            
            
            VehicleUsage usage = new VehicleUsage(v, 2.1m);

            // Assert (Verificar) - Deve arredondar para 3 horas. Custo = 3 * 100 = 300
            Assert.Equal(3m, usage.Hours); 
            Assert.Equal(300m, usage.getTotalCost());
        }

        // TESTE 2: Verifica o cálculo do custo total da obra (Materiais + Mão de Obra)
        [Fact]
        public void ConstructionWork_ShouldCalculateTotalCostCorrectly()
        {
            ConstructionWork work = new ConstructionWork("Obra Teste", "Rua X", 10000m);
            
            
            Material mat = new Material(1, "Cimento", 10m);
            Storage storage = new Storage("Principal");
            storage.addStock(mat, 5); 
            work.addStorage(storage);

            
            Labor labor = new Labor("Pedreiro", 100m, false);
            work.addLabor(labor);

            
            decimal total = work.totalCost();

            // Assert (50 + 100 = 150)
            Assert.Equal(150m, total);
        }

        // TESTE 3: Verifica se a exceção é lançada ao adicionar stock negativo
        [Fact]
        public void Storage_ShouldThrowException_WhenAddingNegativeStock()
        {
            // Arrange
            Storage s = new Storage("Armazém A");
            Material m = new Material(1, "Areia", 5m);

            // Act & Assert
            // Verifica se a sua exceção customizada é lançada
            Assert.Throws<InvalidQuantityException>(() => s.addStock(m, -5));
        }

        // TESTE 4: Verifica se deteta veículo duplicado
        [Fact]
        public void ConstructionWork_ShouldNotAddDuplicateVehicle()
        {
            // Arrange
            ConstructionWork work = new ConstructionWork("Obra Y", "Rua Y", 5000m);
            Vehicle v1 = new Vehicle("Carro", "Ford", "XX-99-XX", 50m);
            Vehicle v2 = new Vehicle("Carro", "Ford", "XX-99-XX", 50m); // Mesma matrícula

            // Act
            work.registerVehicle(v1);
            bool result = work.registerVehicle(v2); // Tenta registar o segundo

            // Assert
            Assert.False(result); // Deve retornar false ou lançar exceção
        }
    }
}