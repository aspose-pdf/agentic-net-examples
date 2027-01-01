// Extract and Enumerate XMP Metadata from PDF
//
// Loads a PDF, binds it to the PdfXmpMetadata facade, enumerates all XMP properties and writes
// their names, values, and namespaces to a text file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputMetadata = "metadata.txt";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // Bind the PDF to the XMP facade – the older Aspose.Pdf versions expose
        // XMP handling through PdfXmpMetadata.BindPdf, not through a Load method.
        using (PdfXmpMetadata xmpFacade = new PdfXmpMetadata())
        {
            xmpFacade.BindPdf(inputPdf);

            // Enumerate all XMP properties. The facade provides a collection of keys
            // (property names) and a TryGetValue method that returns an XmpValue.
            using (StreamWriter writer = new StreamWriter(outputMetadata, false))
            {
                writer.WriteLine($"XMP metadata enumeration for '{inputPdf}':");
                writer.WriteLine();

                foreach (string key in xmpFacade.Keys)
                {
                    // Retrieve the value for the current key.
                    if (!xmpFacade.TryGetValue(key, out XmpValue value))
                        continue; // safety – should not happen.

                    // Derive the namespace URI from the key prefix (e.g., "xmp:CreatorTool").
                    string namespaceUri = string.Empty;
                    int colonPos = key.IndexOf(':');
                    if (colonPos > 0)
                    {
                        string prefix = key.Substring(0, colonPos);
                        try
                        {
                            namespaceUri = xmpFacade.GetNamespaceURIByPrefix(prefix);
                        }
                        catch
                        {
                            // If the prefix is unknown, leave the namespace empty.
                        }
                    }

                    writer.WriteLine($"Name: {key}");
                    writer.WriteLine($"Value: {value.ToStringValue()} ");
                    writer.WriteLine($"Namespace: {namespaceUri}");
                    writer.WriteLine(new string('-', 40));
                }
            }
        }

        Console.WriteLine($"Metadata written to '{outputMetadata}'.");
    }
}
