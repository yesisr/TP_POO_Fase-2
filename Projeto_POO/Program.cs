/// <author>Bruno Paiva (a31496@alunos.ipca.pt)</author>
/// <version>0.1</version>
/// <date>2025-12-17</date>
/// <copyright>Copyright (c) 2025</copyright>

namespace Projeto_POO
{
    internal class Program
    {
        static void Main(string[] args)         // :C = currency (coloca em euros)
        {
            string filePath = "/Users/user/Documents/dados_obra.bin";
            ConstructionWork? work = null;

            
            work = ConstructionWork.loadWork(filePath);
            if (work != null) Console.WriteLine("--- Dados anteriores carregados com sucesso! ---");
            
            bool quit = false;
            Console.WriteLine("=== Sistema de Gestão de Obras de Construção ===\n");
            

            while (!quit)
            {
                Console.WriteLine($"\n=== GESTÃO DE OBRA: {(work?.Description ?? "Nenhuma")} ===");
                Console.WriteLine("1. Criar/Configurar Nova Obra");
                Console.WriteLine("--------------------------------------");
                Console.WriteLine("2. Registar Armazém");
                Console.WriteLine("3. Registar Material ao Armazém");
                Console.WriteLine("4. Registar Trabalhador (Mão de Obra)");
                Console.WriteLine("5. Registar Veículo e Utilização");
                Console.WriteLine("--------------------------------------");
                Console.WriteLine("6. Consultar Registo de Stock");
                Console.WriteLine("7. Consultar Registo de Mão de Obra");
                Console.WriteLine("8. Consultar Registo de Uso de Veículos");
                Console.WriteLine("9. Consultar Estatística (Trabalho/Veículos)");
                Console.WriteLine("--------------------------------------");
                Console.WriteLine("10. Relatório de Custos e Guardar Dados");
                Console.WriteLine("0. Sair");
                Console.Write("Opção: ");

                string opcao = Console.ReadLine() ?? "";

                try
                {
                    switch (opcao)
                    {
                        case "1":
                            Console.Write("Nome da Obra: ");
                            string nome = Console.ReadLine() ?? "Obra S/N"; 

                            Console.Write("Endereço: ");
                            string endereco = Console.ReadLine() ?? ""; 

                            Console.Write("Orçamento Estimado: ");
                            decimal orcamento = decimal.Parse(Console.ReadLine() ?? "0");
                            
                            work = new ConstructionWork(nome, endereco, orcamento);
                            Console.WriteLine("Obra configurada com sucesso!");
                            break;

                        case "2":
                            verifyWork(work);

                            Console.Write("Nome do Armazém: ");
                            string nomeArmazem = Console.ReadLine() ?? "";

                            work!.addStorage(new Storage(nomeArmazem));
                            break;

                        case "3":
                            verifyWork(work);

                            Console.Write("Código do material: ");
                            int code = int.Parse(Console.ReadLine() ?? "0"); 

                            Console.Write("Nome do material: ");
                            string name = Console.ReadLine() ?? "mat";

                            Console.Write("Preço Unitário: ");
                            decimal pric = decimal.Parse(Console.ReadLine() ?? "0");

                            Console.Write("Quantidade a adicionar: ");
                            int qnt = int.Parse(Console.ReadLine() ?? "0");

                            Console.Write("Nome do Armazém: ");
                            string stName = Console.ReadLine() ?? "";

                            Material m = new Material(code, name, pric);
                            work!.addMaterialToStorage(stName, m, qnt);
                            Console.WriteLine("Obra configurada com sucesso!");
                            break;

                        case "4":
                            verifyWork(work);

                            Console.Write("Nome do Trabalhador: ");
                            string trab = Console.ReadLine() ?? "";

                            Console.Write("Custo Total: ");
                            decimal cTrab = decimal.Parse(Console.ReadLine() ?? "0");

                            Console.WriteLine("Subcontratado? s/n");
                            string answer = Console.ReadLine()!.ToLower() ?? "";

                            bool outsource;
                            if (answer == "s") outsource = true; else outsource = false;

                            work!.addLabor(new Labor(trab, cTrab, outsource));

                            break;

                        case "5":
                            verifyWork(work);

                            Console.Write("Tipo de Veículo (ex. Escavadora): ");
                            string tp = Console.ReadLine() ?? "";

                            Console.Write("Modelo: ");
                            string mod = Console.ReadLine() ?? "";

                            Console.Write("Matrícula: ");
                            string p = Console.ReadLine() ?? "";

                            Console.Write("Custo por hora: ");
                            decimal ch = decimal.Parse(Console.ReadLine() ?? "0");

                            work!.registerVehicle(new Vehicle(tp, mod, p, ch));
                            
                            Console.Write("Horas de uso: ");
                            decimal h = decimal.Parse(Console.ReadLine() ?? "0");
                            
                            work.addVehicleUsage(p, h);
                            break;

                        case "6":
                            verifyWork(work);
                            Console.WriteLine("\n--- LISTAGEM DE ARMAZÉNS E MATERIAIS ---");
                            IReadOnlyList<Storage> storages = work!.getStorageList();
                            
                            if (storages.Count == 0) Console.WriteLine("Nenhum armazém registado.");
                            foreach (Storage s in storages) {
                                Console.WriteLine($"\nArmazém: {s.Description}");
                                IReadOnlyList<StorageItem> itens = s.Items;
                                if (itens.Count == 0) Console.WriteLine("  (Vazio)");
                                foreach (StorageItem i in itens) {
                                    Console.WriteLine($"  - {i.Material.Description} | Qtd: {i.Quantity} | Custo: {i.getCost():C}");
                                }
                            }
                            break;

                        case "7":
                            verifyWork(work);
                            Console.WriteLine("\n--- REGISTO DE MÃO DE OBRA ---");
                            IReadOnlyList<Labor> laborList = work!.getLaborList();
                            
                            if (laborList.Count == 0) Console.WriteLine("Sem trabalhadores registados.");
                            foreach (Labor l in laborList) {
                                string sub = l.Subcontracted ? "Subcontratado" : "Não-subcontratado";
                                Console.WriteLine($"  - {l.Description}: {l.Cost:C} - {sub}");
                            }
                            break;
                        
                        case "8":
                            verifyWork(work);
                            Console.WriteLine("\n--- UTILIZAÇÃO DE VEÍCULOS ---");
                            IReadOnlyList<VehicleUsage> usages = work!.getVehicleUsageList();
                            
                            if (usages.Count == 0) Console.WriteLine("Sem utilizações registadas.");
                            foreach (VehicleUsage vu in usages) {
                                Vehicle v = vu.Vehicle;
                                Console.WriteLine($"  - Veículo: {v.Plate} ({v.Model})");
                                Console.WriteLine($"    Horas: {vu.Hours:N2}h | Custo/Hora: {v.Cost:C} | Total: {vu.getTotalCost():C}");
                            }
                            break;
                        
                        
                            
                        case "9":
                            verifyWork(work);

                            Console.WriteLine("\n--- ESTATÍSTICAS DE MÉDIAS ---");
                            Console.WriteLine($"Média de Custo por Trabalhador: {work!.getAverageLaborCost():C}");
                            Console.WriteLine($"Média de Horas por Uso de Veículo: {work.getAverageVehicleUsage():N2} horas");
                            break;

                        case "10":
                            verifyWork(work);
                            Console.WriteLine(work!.getReportContent());
                            
                            if (work!.saveWork(filePath))
                                Console.WriteLine(">>> Dados guardados em ficheiro binário!");
                            break;

                        case "0":
                            quit = true;
                            break;

                        default:
                            Console.WriteLine("Opção inválida.");
                            break;
                    }
                }
                catch (InvalidQuantityException ex) { Console.WriteLine($"\n[ERRO QUANTIDADE]: {ex.Message}"); }
                catch (MaterialNotFoundException ex) { Console.WriteLine($"\n[ERRO MATERIAL]: {ex.Message}"); }
                catch (StorageNotFoundException ex) { Console.WriteLine($"\n[ERRO ARMAZÉM]: {ex.Message}"); }
                catch (VehicleNotFoundException ex) { Console.WriteLine($"\n[ERRO VEÍCULO]: {ex.Message}"); }
                catch (Exception ex)
                {
                    Console.WriteLine($"\n[ERRO INESPERADO]: {ex.Message}");
                }
                if(quit) {
                    Console.WriteLine("\nPrima qualquer tecla para continuar...");
                    Console.Read();
                }
            }

            #region Extra

            static void verifyWork(ConstructionWork? work)
            {
                if (work == null) throw new ConstructionWorkNotFoundException("Deve criar ou carregar uma obra primeiro (Opção 1).");
            }

            #endregion
        }
    }
}