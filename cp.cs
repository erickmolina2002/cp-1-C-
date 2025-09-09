using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace CheckPoint1
{
    internal static class Program
    {
        private static void Main(string[] args)
        {
            Console.WriteLine("=== CHECKPOINT 1 - FUNDAMENTOS C# - Turma  3ESPY ===\n");

            Console.WriteLine("1. Testando DemonstrarTiposDados...");
            Console.WriteLine(DemonstrarTiposDados());

            Console.WriteLine("\n2. Testando CalculadoraBasica (SWITCH)...");
            Console.WriteLine($"10 + 5 = {CalculadoraBasica(10, 5, '+')}");
            Console.WriteLine($"10 * 5 = {CalculadoraBasica(10, 5, '*')}");
            Console.WriteLine($"10 / 2 = {CalculadoraBasica(10, 2, '/')}");
            Console.WriteLine($"10 / 0 = {CalculadoraBasica(10, 0, '/')}");
            Console.WriteLine($"Operador inválido: {CalculadoraBasica(10, 5, '%')}");


            Console.WriteLine("\n3. Testando ValidarIdade (IF/ELSE)...");
            Console.WriteLine($"Idade 10: {ValidarIdade(10)}");
            Console.WriteLine($"Idade 17: {ValidarIdade(17)}");
            Console.WriteLine($"Idade 30: {ValidarIdade(30)}");
            Console.WriteLine($"Idade 70: {ValidarIdade(70)}");
            Console.WriteLine($"Idade -5: {ValidarIdade(-5)}");

            Console.WriteLine("\n4. Testando ConverterString...");
            Console.WriteLine(ConverterString("123", "int"));
            Console.WriteLine(ConverterString("abc", "int"));
            Console.WriteLine(ConverterString("99.99", "double"));
            Console.WriteLine(ConverterString("true", "bool"));

            Console.WriteLine("\n5. Testando ClassificarNota (SWITCH)...");
            Console.WriteLine($"Nota 9.5: {ClassificarNota(9.5)}");
            Console.WriteLine($"Nota 7.1: {ClassificarNota(7.1)}");
            Console.WriteLine($"Nota 6.8: {ClassificarNota(6.8)}");
            Console.WriteLine($"Nota 4.9: {ClassificarNota(4.9)}");
            Console.WriteLine($"Nota 11: {ClassificarNota(11)}");

            Console.WriteLine("\n6. Testando GerarTabuada (FOR)...");
            Console.Write(GerarTabuada(7));

            Console.WriteLine("\n7. Testando JogoAdivinhacao (WHILE)...");
            Console.Write(JogoAdivinhacao(63, new int[]{50, 75, 63}));

            Console.WriteLine("\n8. Testando ValidarSenha (DO-WHILE)...");
            Console.WriteLine($"Senha 'senhafraca':\n{ValidarSenha("senhafraca")}");
            Console.WriteLine($"\nSenha 'SenhaValida@123':\n{ValidarSenha("SenhaValida@123")}");

            Console.WriteLine("\n9. Testando AnalisarNotas (FOREACH)...");
            Console.WriteLine(AnalisarNotas(new double[]{8.5, 7.0, 9.2, 6.5, 10.0, 4.2}));

            Console.WriteLine("\n10. Testando ProcessarVendas (FOREACH múltiplo)...");
            double[] vendas = { 1000, 500, 300, 800, 200 };
            string[] categorias = { "A", "A", "C", "B", "C" };
            double[] comissoes = { 0.10, 0.07, 0.05 };
            string[] nomesCategorias = { "A", "B", "C" };
            Console.Write(ProcessarVendas(vendas, categorias, comissoes, nomesCategorias));

            Console.WriteLine("\n=== RESUMO: TODAS AS ESTRUTURAS FORAM TESTADAS ===");
            Console.WriteLine("✅ IF/ELSE: Testado na validação de idade");
            Console.WriteLine("✅ SWITCH: Testado na calculadora e classificação de notas");
            Console.WriteLine("✅ FOR: Testado na tabuada");
            Console.WriteLine("✅ WHILE: Testado no jogo de adivinhação");
            Console.WriteLine("✅ DO-WHILE: Testado na validação de senha");
            Console.WriteLine("✅ FOREACH: Testado na análise de notas e processamento de vendas");

            Console.WriteLine("\nPressione qualquer tecla para sair...");
            Console.ReadKey();
        }

        private static string DemonstrarTiposDados()
        {
            int numeroInteiro = 42;
            var numeroDecimal = 3.14;
            bool valorBooleano = true;
            char umCaractere = 'A';
            string texto = "Olá, C#";

            return $"Inteiro: {numeroInteiro}, Decimal: {numeroDecimal}, Booleano: {valorBooleano}, Caractere: {umCaractere}, Texto: {texto}";
        }
        
        private static double CalculadoraBasica(double num1, double num2, char operador)
        {
            switch (operador)
            {
                case '+':
                    return num1 + num2;
                case '-':
                    return num1 - num2;
                case '*':
                    return num1 * num2;
                case '/':
                    if (num2 == 0)
                    {
                        return 0;
                    }
                    return num1 / num2;
                default:
                    return -1;
            }
        }

        private static string ValidarIdade(int idade)
        {
            if (idade < 0 || idade > 120)
            {
                return "Idade inválida";
            }
            else if (idade < 12)
            {
                return "Criança";
            }
            else if (idade < 18)
            {
                return "Adolescente";
            }
            else if (idade <= 65)
            {
                return "Adulto";
            }
            else
            {
                return "Idoso";
            }
        }

        private static string ConverterString(string valor, string tipoDesejado)
        {
            switch (tipoDesejado)
            {
                case "int":
                    if (int.TryParse(valor, out int valorInteiro))
                    {
                        return $"int: {valorInteiro}";
                    }
                    else
                    {
                        return "Conversão impossível para int";
                    }
                case "double":
                    if (double.TryParse(valor, out double valorDouble))
                    {
                        return $"double: {valorDouble}";
                    }
                    else
                    {
                        return "Conversão impossível para double";
                    }
                case "bool":
                    if (bool.TryParse(valor, out bool valorBool))
                    {
                        return $"bool: {valorBool}";
                    }
                    else
                    {
                        return "Conversão impossível para bool";
                    }
                default:
                    return "Tipo desejado inválido.";
            }
        }
        
        private static string ClassificarNota(double nota)
        {
            switch (nota)
            {
                case >= 9.0 and <= 10.0:
                    return "Excelente";
                case >= 7.0 and < 9.0:
                    return "Bom";
                case >= 5.0 and < 7.0:
                    return "Regular";
                case >= 0.0 and < 5.0:
                    return "Insuficiente";
                default:
                    return "Nota inválida";
            }
        }

        private static string GerarTabuada(int numero)
        {
            if (numero <= 0)
            {
                return "Número inválido";
            }

            var construtorDeString = new StringBuilder();
            for (int i = 1; i <= 10; i++)
            {
                construtorDeString.AppendLine($"{numero} x {i} = {numero * i}");
            }
            return construtorDeString.ToString();
        }
        
        private static string JogoAdivinhacao(int numeroSecreto, int[] tentativas)
        {
            var historico = new StringBuilder();
            int indice = 0;

            while (indice < tentativas.Length)
            {
                int palpite = tentativas[indice];
                historico.Append($"Tentativa {indice + 1}: {palpite} - ");

                if (palpite < numeroSecreto)
                {
                    historico.AppendLine("muito baixo");
                }
                else if (palpite > numeroSecreto)
                {
                    historico.AppendLine("muito alto");
                }
                else
                {
                    historico.AppendLine("correto!");
                    break;
                }
                indice++;
            }
            return historico.ToString();
        }

        private static string ValidarSenha(string senha)
        {
            var mensagensDeErro = new List<string>();

            if (senha.Length < 8)
            {
                mensagensDeErro.Add("A senha deve ter pelo menos 8 caracteres.");
            }

            bool temNumero = false;
            bool temMaiuscula = false;
            bool temEspecial = false;
            string caracteresEspeciais = "!@#$%&*";

            if (senha.Length > 0)
            {
                int i = 0;
                do
                {
                    char caractereAtual = senha[i];
                    if (char.IsDigit(caractereAtual))
                    {
                        temNumero = true;
                    }
                    if (char.IsUpper(caractereAtual))
                    {
                        temMaiuscula = true;
                    }
                    if (caracteresEspeciais.Contains(caractereAtual))
                    {
                        temEspecial = true;
                    }
                    i++;
                } while (i < senha.Length);
            }

            if (!temNumero)
            {
                mensagensDeErro.Add("A senha deve ter pelo menos 1 número.");
            }
            if (!temMaiuscula)
            {
                mensagensDeErro.Add("A senha deve ter pelo menos 1 letra maiúscula.");
            }
            if (!temEspecial)
            {
                mensagensDeErro.Add($"A senha deve ter pelo menos 1 caractere especial ({caracteresEspeciais}).");
            }

            if (mensagensDeErro.Count == 0)
            {
                return "Senha válida";
            }
            else
            {
                return string.Join("\n", mensagensDeErro);
            }
        }
        
        private static string AnalisarNotas(double[] notas)
        {
            if (notas == null || notas.Length == 0)
            {
                return "Nenhuma nota para analisar";
            }

            double somaTotal = 0;
            double maiorNota = notas[0];
            double menorNota = notas[0];
            int totalAprovados = 0;
            int contagemA = 0, contagemB = 0, contagemC = 0, contagemD = 0, contagemF = 0;

            foreach (double nota in notas)
            {
                somaTotal += nota;

                if (nota > maiorNota) maiorNota = nota;
                if (nota < menorNota) menorNota = nota;
                if (nota >= 7.0) totalAprovados++;

                if (nota >= 9.0) contagemA++;
                else if (nota >= 8.0) contagemB++;
                else if (nota >= 7.0) contagemC++;
                else if (nota >= 5.0) contagemD++;
                else contagemF++;
            }

            double media = somaTotal / notas.Length;

            var resultado = new StringBuilder();
            resultado.AppendLine($"Média: {media:F1}");
            resultado.AppendLine($"Aprovados: {totalAprovados}");
            resultado.AppendLine($"Maior nota: {maiorNota}");
            resultado.AppendLine($"Menor nota: {menorNota}");
            resultado.Append($"Distribuição: A: {contagemA}, B: {contagemB}, C: {contagemC}, D: {contagemD}, F: {contagemF}");
            
            return resultado.ToString();
        }

        private static string ProcessarVendas(double[] vendas, string[] categorias, double[] comissoes, string[] nomesCategorias)
        {
            var vendasPorCategoria = new Dictionary<string, double>();
            var comissoesPorCategoria = new Dictionary<string, double>();

            foreach (var nomeCat in nomesCategorias)
            {
                vendasPorCategoria[nomeCat] = 0;
                comissoesPorCategoria[nomeCat] = 0;
            }
            
            for (int i = 0; i < vendas.Length; i++)
            {
                double valorVenda = vendas[i];
                string categoriaVenda = categorias[i];
                double percentualComissao = 0;

                for (int j = 0; j < nomesCategorias.Length; j++)
                {
                    if (nomesCategorias[j] == categoriaVenda)
                    {
                        percentualComissao = comissoes[j];
                        break;
                    }
                }
                
                double valorComissao = valorVenda * percentualComissao;
                vendasPorCategoria[categoriaVenda] += valorVenda;
                comissoesPorCategoria[categoriaVenda] += valorComissao;
            }

            var relatorio = new StringBuilder();
            var culturaBrasileira = new CultureInfo("pt-BR");

            foreach (var nomeCategoria in nomesCategorias)
            {
                double totalVendas = vendasPorCategoria[nomeCategoria];
                double totalComissoes = comissoesPorCategoria[nomeCategoria];
                relatorio.AppendLine(
                    $"Categoria {nomeCategoria}: Vendas {totalVendas.ToString("C", culturaBrasileira)}, " +
                    $"Comissão {totalComissoes.ToString("C", culturaBrasileira)}"
                );
            }
            return relatorio.ToString();
        }
    }
}
