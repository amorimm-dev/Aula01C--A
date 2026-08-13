string nomeCliente = "Isaque";
int idadeCliente = 17;
double valorBike = 1799.99;
string modeloBike = "Vikingx";
bool clienteAtivo = true;

Console.WriteLine($"Nome do cliente: {nomeCliente}");
Console.WriteLine($"Idade do cliente: {idadeCliente}");
Console.WriteLine($"Valor da Bike:{valorBike} | Modelo da bike:{modeloBike}");
Console.WriteLine($"Cliente está ativo? {clienteAtivo}");

//  Calculando do Imposto da bike

const double juros = 0.10;
double valorImposto = valorBike * juros;
Console.WriteLine($"O valor do imposto da bike é: {valorImposto:N2}");




//int anosAutonomia = 450;
//double capacidadeBateria = 75.5;
//string modeloVeiculo = "Byd";
//bool carregamentoRapido = true;

//Console.WriteLine($"Veiculo: {modeloVeiculo}");
//Console.WriteLine($"Autonomia: {anosAutonomia} km | Bateria: {capacidadeBateria} Kwh");
//Console.Write($"Possui carregamneto Rapido: {carregamentoRapido}");

////Verificar quanto pagar de imposto ao comprar um carro Elétrico

//const double juros = 0.10; // 10%
//double precoVeiculo = 20000.00;

//double valorImposto = precoVeiculo * juros;
//Console.WriteLine($"O valor do imposto é R$ {valorImposto:N2}");
