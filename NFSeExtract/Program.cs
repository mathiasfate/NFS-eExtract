using System.Globalization;
using System.Xml.Linq;

namespace NFSeExtract;

public class Program
{
    public static void Main(string[] args)
    {
        Console.Write("Qual nota gostaria de extrair os dados?");
        var notaInput = Console.ReadLine()!;
        
        XDocument notaXml = XDocument.Load($"Notas/nota_fiscal_{notaInput}.xml");
        
        var numeroStr = notaXml.Descendants("Numero").First().Value;
        if (string.IsNullOrWhiteSpace(numeroStr))
            throw new InvalidOperationException("O campo numero é nulo ou vazio.");
        var prestadorStr = notaXml.Descendants("Prestador").Descendants("CNPJ").First().Value;
        if (string.IsNullOrWhiteSpace(prestadorStr))
            throw new InvalidOperationException("O campo Prestador é nulo ou vazio.");
        var tomadorStr = notaXml.Descendants("Tomador").Descendants("CNPJ").First().Value;
        if (string.IsNullOrWhiteSpace(tomadorStr))
            throw new InvalidOperationException("O campo Tomador é nulo ou vazio.");
        var dataEmissaoStr = notaXml.Descendants("DataEmissao").First().Value;
        if (string.IsNullOrWhiteSpace(dataEmissaoStr))
            throw new InvalidOperationException("O campo Data de emissao é nulo ou vazio.");
        var descricaoStr = notaXml.Descendants("Servico").Descendants("Descricao").First().Value;
        if (string.IsNullOrWhiteSpace(descricaoStr))
            throw new InvalidOperationException("O campo Descricao é nulo ou vazio.");
        var valorStr = notaXml.Descendants("Servico").Descendants("Valor").First().Value;
        if (string.IsNullOrWhiteSpace(valorStr))
            throw new InvalidOperationException("O campo Valor é nulo ou vazio.");
        
        var notaObject = new Notas()
        {
            Numero = int.Parse(numeroStr),
            Prestador = prestadorStr,
            Tomador = tomadorStr,
            DataEmissao = DateOnly.Parse(dataEmissaoStr),
            Descricao = dataEmissaoStr,
            Valor = double.Parse(valorStr, CultureInfo.InvariantCulture)
        };
        
        using var dataBase = new AppDbContext();
        dataBase.Notas.Add(notaObject);   
        var retorno = dataBase.SaveChanges();
        if (retorno == 1)
        {
            Console.WriteLine("Dados gravados com sucesso!");
        }
        else
        {
            throw new InvalidOperationException("Inserção falhou.");
        }



    }
}