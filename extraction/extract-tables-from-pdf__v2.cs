// Open a PDF document and instantiate a TableAbsorber object to prepare for table extraction.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Open the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Instantiate TableAbsorber – prepares for table extraction
            TableAbsorber absorber = new TableAbsorber();

            // Visit each page to absorb tables
            foreach (Page page in doc.Pages)
            {
                absorber.Visit(page);
            }

            // The absorbed tables are available via absorber.TableList
            Console.WriteLine($"Extracted {absorber.TableList.Count} tables.");
        }
    }
}
