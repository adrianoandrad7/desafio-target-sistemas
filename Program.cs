using System;
using System.Linq;

decimal[] faturamentos =
{
    1000, 2000, 1500, 0, 0, 3000, 4000, 2500
};

var diasComFaturamento = faturamentos
    .Where(f => f > 0)
    .ToArray();

decimal menor = diasComFaturamento.Min();
decimal maior = diasComFaturamento.Max();
decimal media = diasComFaturamento.Average();

int diasAcimaMedia =
    diasComFaturamento.Count(f => f > media);

Console.WriteLine($"Menor faturamento: {menor}");
Console.WriteLine($"Maior faturamento: {maior}");
Console.WriteLine($"Média: {media}");
Console.WriteLine($"Dias acima da média: {diasAcimaMedia}");