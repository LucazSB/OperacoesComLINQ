using OperacoesComLINQ;

/*
Fluxo Padrão: Estágio 1 (Origem Dados) > Estágio 2 > ... > Estágio N
 
LINQ - Categorias de operações para manipulação de coleções
============================================================
 
Filtro (+)      | coleção c/ tam menor/igual atendendo condição | Where, Distinct
Projeção (+)    | coleção transformada, do mesmo tipo ou não     | Select, SelectMany
Ordenação (+)   | coleção ordenada pela expressão lambda        | OrderBy, ThenBy
Agregação (*)   | valor único a partir de operação de acúmulo   | Sum, Min, Max
Agrupamento (+) | coleção de grupos onde a chave é o argumento  | GroupBy
Elementos (*)   | elemento único T a partir do argumento        | First, Last, MinBy
Existência (*)  | booleano a partir da operação e argumento     | All, Any, Contains
Conversão (*)   | coleção em outra estrutura                    | ToList, ToArray
 
+ operações avalidas sob demanda (yield)
* operações avalidas imediatamente
*/

//Abre o arquivo "musicas.csv" para leitura usando um FileStream, garantindo que o recurso seja liberado corretamente após o uso
using var arquivo = new FileStream("musicas.csv", FileMode.Open, FileAccess.Read);
using var stream = new StreamReader(arquivo);//Cria um StreamReader para ler o conteúdo do arquivo, permitindo a leitura linha por linha

void ExibirMusicas(IEnumerable<Musica> musicas)
{
    var contador = 1;
    foreach (var musica in musicas)
    {
        Console.WriteLine($"Título: {musica.Titulo}, Artista: {musica.Artista}, Duração: {musica.Duracao} segundos, Gênero: {musica.Genero}");
        contador++;
        if (contador == 200) break;//mostra apenas as primeiras 200 músicas para evitar sobrecarregar a saída do console
    }
}

IEnumerable<Musica> ObterMusicas(StreamReader stream)
{
    var linha = stream.ReadLine(); //Lê linha a linha do arquivo, a primeira linha é o cabeçalho, então é ignorada
    while (linha is not null)
    {

        var partes = linha.Split(';'); //Separa os dados usando o ponto e vírgula como delimitador
        var musica = new Musica
        {
            Titulo = partes[0],
            Artista = partes[1],
            Duracao = int.Parse(partes[2]),
            Genero = partes[3]
        };
        yield return musica;//Retorna a música atual e continua a execução na próxima chamada, permitindo a leitura eficiente de grandes arquivos sem carregar tudo na memória
        linha = stream.ReadLine();//Lê a próxima linha do arquivo
    }

}

void OperacoesDeFiltroEOrdenacao(StreamReader stream)
{
    //Aplica os filtros usando LINQ para obter apenas as músicas do artista
    var musicas = ObterMusicas(stream)
    .Where(musica => musica.Genero == "Heavy Metal")//Expressão lambda (arrow function em JS) para filtrar músicas do gênero "Heavy Metal, e utilizando o LINQ"
    .OrderBy(musica => musica.Titulo)//Expressão lambda (arrow function em JS) para ordenar músicas por título, e utilizando o LINQ"
    .ThenBy(musica => musica.Duracao);//Expressão lambda (arrow function em JS) para ordenar músicas por duração, e utilizando o LINQ"
    //.Take(150);//Limita a exibição às primeiras 150 músicas para evitar sobrecarregar a saída do console
    //.Skip(10);//Pula as primeiras 150 músicas para mostrar as próximas, evitando sobrecarregar a saída do console

    ExibirMusicas(musicas);
}

void OperacaoDeProjecao(StreamReader stream)
{
    var artistas = ObterMusicas(stream)
                .Select(musica => musica.Artista) //Seleciona apenas os artistas das músicas usando LINQ
                .Distinct() //Remove os artistas duplicados usando LINQ
                .OrderBy(artista => artista); //Ordena os artistas em ordem alfabética usando LINQ

    foreach (var artista in artistas)
    {
        Console.WriteLine(artista); //Exibe os artistas únicos no console
    }
}

void OperacoesDeProjecao2(StreamReader stream)
{
    var generos = ObterMusicas(stream)
         .Select(musica => musica.Genero) //Seleciona apenas os gêneros das músicas usando LINQ
         .Distinct() //Remove os gêneros duplicados usando LINQ
         .OrderBy(genero => genero); //Ordena os gêneros em ordem alfabética usando LINQ

    foreach (var genero in generos)
    {
        Console.WriteLine(genero);
    }
}

void EstatisticasDeMusicas(StreamReader stream)
{
    //operações de agregação usando LINQ para obter estatísticas sobre as músicas, como total, duração, etc.
    var musicas = ObterMusicas(stream).ToList();//Converte o resultado da função ObterMusicas para uma lista para permitir múltiplas iterações e operações de agregação
    var millisegundosPorDia = 86400000; //Calcula o número de milissegundos em um dia para converter a duração total das músicas em dias (24 * 60 * 60 * 1000);
    Console.WriteLine($"Total de músicas: {musicas.Count()} na coleção"); //Conta o total de músicas usando LINQ
    Console.WriteLine($"Existem {musicas.Count(m => m.Duracao >= 240000)} músicas com mais do que 4 minutos na coleção");//Conta o número de músicas com duração maior que 4 minutos usando LINQ
    Console.WriteLine($"A Música mais curta da lista tem: {musicas.Min(m => m.Duracao)} milissegundos"); //Encontra a duração da música mais curta usando LINQ
    Console.WriteLine($"A Música mais longa da lista tem: {musicas.Max(m => m.Duracao)} milissegundos"); //Encontra a duração da música mais longa usando LINQ
    Console.WriteLine($"Duração média das músicas da lista: {musicas.Average(m => m.Duracao)} milissegundos"); //Calcula a duração média das músicas usando LINQ
    Console.WriteLine($"Voce levaria: {(musicas.Sum(m => m.Duracao)) / millisegundosPorDia} dia(s) ouvindo toda a lista de músicas"); //Calcula a duração total das músicas usando LINQ
}

void OperacoesDeAgrupamento(StreamReader stream)
{
    var artistas = ObterMusicas(stream).GroupBy(m => m.Artista).Take(10);

    Console.WriteLine("\nArtista - Quantidade de Músicas");
    foreach (var artista in artistas)
    {
        Console.WriteLine($"\nArtista: {artista.Key} com {artista.Count()} músicas"); //Exibe o nome do artista e a quantidade de músicas associadas a ele usando LINQ
        foreach (var musica in artista)
        {
            Console.WriteLine($" Música: {musica.Titulo}");
        }
    }
}

void OperacoesDeObtencaoDeElementos(StreamReader stream)
{
    var musicas = ObterMusicas(stream).ToList(); //Converte o resultado da função ObterMusicas para uma lista para permitir múltiplas iterações e operações de obtenção de elementos
    var primeiraMusica = musicas.FirstOrDefault(); //Obtém a primeira música da lista usando LINQ, retornando null se a lista estiver vazia
    Console.WriteLine($"Primeira música: {primeiraMusica?.Titulo} - {primeiraMusica?.Artista}");

    var musicaComMaiorDuracao = musicas.MaxBy(m => m.Duracao); //Obtém a música com a maior duração usando LINQ
    Console.WriteLine($"Música com maior duração: {musicaComMaiorDuracao?.Titulo} - {musicaComMaiorDuracao?.Artista} com {musicaComMaiorDuracao?.Duracao} milissegundos");
}

void ArtistasComMaisMusicas(StreamReader stream)
{
    var artistasComMaisMusicas = ObterMusicas(stream)
    .GroupBy(m => m.Artista)
    .Select(g => new { Artista = g.Key, Musicas = g, Quantidade = g.Count() })
    .MaxBy(m => m.Quantidade);//Agrupa as músicas por artista, seleciona o artista com a maior quantidade de músicas usando LINQ

    //Exibe o nome do artista com mais músicas e a quantidade de músicas associadas a ele usando LINQ
    Console.WriteLine($"Artista com mais músicas: {artistasComMaisMusicas?.Artista} com {artistasComMaisMusicas?.Quantidade} músicas");
}

void OperacoesDeVerificacaoDeExistencia(StreamReader stream)
{
    var musicas = ObterMusicas(stream).ToList();//Converte o resultado do ObterMusicas uma lista para permitir múltiplas iterações e operações de verificação de existência

    var artistas = musicas
                    .GroupBy(m => m.Artista) //Agrupa as músicas por artista usando LINQ
                    .Where(g => g.Any(m => m.Duracao >= 360000)); //Filtra os grupos de artistas para incluir apenas aqueles ao menos uma música com duração maior ou igual a 360.000 ms 
    Console.WriteLine("\nArtistas com pelo menos uma música com duração maior ou igual a 6 minutos:");
    foreach (var artista in artistas)
    {
        Console.WriteLine($"\tArtista - {artista.Key}"); //Exibe o nome do artista que atende à condição usando LINQ
    }

    //Agrupa as músicas por artista e filtra para incluir apenas aqueles em que as músicas são de "Heavy Metal" 
    var metal = musicas.GroupBy(m => m.Artista).Where(g => g.Any(m => m.Genero.Contains("Heavy Metal")));

    Console.WriteLine("\nArtistas com músicas de Heavy Metal:");
    foreach (var artista in metal)
    {
        Console.WriteLine($"\tArtista - {artista.Key}"); //Exibe o nome do artista que atende à condição usando LINQ
    }
}

//EstatisticasDeMusicas(stream); //Chama a função para exibir as estatísticas das músicas, utilizando o StreamReader para ler os dados do arquivo CSV
OperacoesDeVerificacaoDeExistencia(stream);