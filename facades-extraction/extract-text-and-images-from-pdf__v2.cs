// Extract Text and Images from PDF using PdfExtractor
//
// Demonstrates loading a PDF with Aspose.Pdf.Facades.PdfExtractor, extracting all text to a .txt
// file and saving each embedded image as separate PNG files.
//
// Aspose.PDF for .NET 26.12.0 example (Facades extraction), compile-tested before publishing.

using System;
using System.IO;
using System.Text;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputText = "extracted.txt";
        const string imagesFolder = "Images";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdf}");
            return;
        }

        // Ensure the images output directory exists
        Directory.CreateDirectory(imagesFolder);

        // PdfExtractor implements IDisposable, so wrap it in a using block
        using (PdfExtractor extractor = new PdfExtractor())
        {
            // Load the PDF document
            extractor.BindPdf(inputPdf);

            // ----------- Extract Text -----------
            extractor.ExtractText();
            string extractedText;
            using (MemoryStream textStream = new MemoryStream())
            {
                // GetText writes the extracted text into the provided stream
                extractor.GetText(textStream);
                textStream.Position = 0;
                using (StreamReader reader = new StreamReader(textStream, Encoding.UTF8))
                {
                    extractedText = reader.ReadToEnd();
                }
            }
            // Write the extracted text to a file
            File.WriteAllText(outputText, extractedText);

            // ----------- Extract Images -----------
            extractor.ExtractImage();
            int imageIndex = 1;
            while (extractor.HasNextImage())
            {
                string imagePath = Path.Combine(imagesFolder, $"Image_{imageIndex}.png");
                using (FileStream imgStream = new FileStream(imagePath, FileMode.Create, FileAccess.Write))
                {
                    // GetNextImage writes the current image into the provided stream
                    extractor.GetNextImage(imgStream);
                }
                imageIndex++;
            }
        }

        Console.WriteLine($"Text extraction completed: {outputText}");
        Console.WriteLine($"Image extraction completed: {imagesFolder}");
    }
}
