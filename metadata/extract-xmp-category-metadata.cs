// Extract XMP Category Metadata from PDF
//
// Shows how to read XMP metadata from a PDF with Aspose.Pdf, filter the myNs:category elements, and
// save the extracted values to a text file.
//
// Aspose.PDF for .NET 26.11.0 example (Metadata), compile-tested before publishing.

using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml.Linq;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputTxtPath = "CategoryXmp.txt";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdfPath))
        {
            // Retrieve the raw XMP packet via the core API
            using (MemoryStream xmpStream = new MemoryStream())
            {
                doc.GetXmpMetadata(xmpStream);

                if (xmpStream.Length == 0)
                {
                    Console.WriteLine("No XMP metadata found in the PDF.");
                    File.WriteAllText(outputTxtPath, string.Empty, Encoding.UTF8);
                    return;
                }

                // Convert the byte array to a UTF‑8 string
                string xmpXml = Encoding.UTF8.GetString(xmpStream.ToArray());

                // Parse the XML
                XDocument xmpDoc = XDocument.Parse(xmpXml);

                // Find all elements whose local name is "category" (namespace prefix "myNs")
                var categoryElements = xmpDoc
                    .Descendants()
                    .Where(e => e.Name.LocalName == "category")
                    .Select(e => e.Value.Trim())
                    .Where(v => !string.IsNullOrEmpty(v))
                    .ToList();

                // Prepare the output content
                string outputContent = string.Join(Environment.NewLine, categoryElements);

                // Save the filtered categories to a text file
                File.WriteAllText(outputTxtPath, outputContent, Encoding.UTF8);

                Console.WriteLine($"Extracted {categoryElements.Count} category value(s) to '{outputTxtPath}'.");
            }
        }
    }
}
