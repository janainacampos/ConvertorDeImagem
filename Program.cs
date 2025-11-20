using System;
using System.IO;
using System.Drawing;
using Svg;

class Program
{
    static void Main(string[] args)
    {
        // Pasta onde estão os SVGs
        string pastaEntrada = @"C:\Users\janap\OneDrive\Desktop\Convertor de imagem\Convertor de imagem\ConvertorDeImagem";
        // Pasta de saída (pode ser a mesma ou outra)
        string pastaSaida = pastaEntrada;

        // Define tamanho desejado (exemplo: 1024x1024)
        int largura = 1024;
        int altura = 1024;

        // Pega todos os arquivos .svg da pasta
        string[] arquivosSvg = Directory.GetFiles(pastaEntrada, "*.svg");

        foreach (var arquivoSvg in arquivosSvg)
        {
            try
            {
                // Carrega o SVG
                var svgDoc = SvgDocument.Open(arquivoSvg);

                // Gera nome de saída trocando extensão para .png
                string nomeSaida = Path.Combine(
                    pastaSaida,
                    Path.GetFileNameWithoutExtension(arquivoSvg) + ".png"
                );

                // Renderiza com tamanho definido
                using (var bitmap = svgDoc.Draw(largura, altura))
                {
                    bitmap.Save(nomeSaida, System.Drawing.Imaging.ImageFormat.Png);
                }

                Console.WriteLine($"Convertido: {arquivoSvg} → {nomeSaida}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao converter {arquivoSvg}: {ex.Message}");
            }
        }

        Console.WriteLine("Conversão concluída!");
    }
}
