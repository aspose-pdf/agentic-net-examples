// List PDF Files Requiring an Open Password
//
// Scans a folder for PDF files, uses Aspose.Pdf.Facades.PdfFileInfo to detect PDFs that are
// protected with an open password, and writes the paths of those files to a text report.
//
// Aspose.PDF for .NET 26.11.0 example (Facades protection), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        // Resolve the input directory relative to the executable location.
        string inputDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "pdfs");
        if (!Directory.Exists(inputDirectory))
        {
            Console.WriteLine($"Input directory '{inputDirectory}' not found. Creating it.");
            Directory.CreateDirectory(inputDirectory);
        }

        // Resolve the output file path relative to the executable location.
        string outputFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "password_protected_files.txt");
        // Ensure the output file starts empty.
        File.WriteAllText(outputFile, string.Empty);

        // Retrieve all PDF files in the specified directory.
        string[] pdfFiles = Directory.GetFiles(inputDirectory, "*.pdf", SearchOption.TopDirectoryOnly);
        if (pdfFiles.Length == 0)
        {
            Console.WriteLine("No PDF files found to process.");
        }

        foreach (string pdfPath in pdfFiles)
        {
            try
            {
                // PdfFileInfo implements IDisposable, so wrap it in a using block.
                using (PdfFileInfo pdfInfo = new PdfFileInfo())
                {
                    // Bind the PDF file to the PdfFileInfo instance.
                    pdfInfo.BindPdf(pdfPath);

                    // Evaluate whether the PDF has an open password.
                    if (pdfInfo.HasOpenPassword)
                    {
                        // Append the file path to the output list.
                        File.AppendAllText(outputFile, pdfPath + Environment.NewLine);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error processing '{pdfPath}': {ex.Message}");
            }
        }

        Console.WriteLine($"Password‑protected PDF list saved to '{outputFile}'.");
    }
}
