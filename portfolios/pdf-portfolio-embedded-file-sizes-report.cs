// Generate Report of Embedded File Sizes in a PDF Portfolio
//
// Loads a PDF portfolio, enumerates its embedded files, and writes each file's size in bytes to a
// text report.
//
// Aspose.PDF for .NET 26.11.0 example (Portfolios), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string portfolioPath = "portfolio.pdf";
        const string reportPath    = "sizes_report.txt";

        if (!File.Exists(portfolioPath))
        {
            Console.Error.WriteLine($"File not found: {portfolioPath}");
            return;
        }

        // Load the PDF Portfolio
        using (Document doc = new Document(portfolioPath))
        {
            // The Collection property holds the embedded files (FileSpecification objects)
            var embeddedFiles = doc.Collection;

            // Prepare the report file
            using (StreamWriter writer = new StreamWriter(reportPath, false))
            {
                // Enumerate each embedded file and write its size in bytes
                foreach (FileSpecification fileSpec in embeddedFiles)
                {
                    long sizeInBytes = 0;

                    // Prefer the size stored in the file specification parameters if available
                    if (fileSpec.Params != null && fileSpec.Params.Size > 0)
                    {
                        sizeInBytes = fileSpec.Params.Size;
                    }
                    else
                    {
                        // Fallback: read the content stream to determine length
                        using (MemoryStream ms = new MemoryStream())
                        {
                            fileSpec.Contents.CopyTo(ms);
                            sizeInBytes = ms.Length;
                        }
                    }

                    writer.WriteLine($"{fileSpec.Name}: {sizeInBytes} bytes");
                }
            }
        }

        Console.WriteLine($"Size report written to '{reportPath}'.");
    }
}
