// Clear Custom XMP Entries by Namespace Prefix
//
// Loads a PDF, extracts its XMP metadata, removes all custom entries that use a specified namespace
// prefix, and saves the cleaned PDF.
//
// Aspose.PDF for .NET 26.11.0 example (Metadata), compile-tested before publishing.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "MyNsCleared.pdf";
        const string targetPrefix = "myNs"; // namespace prefix to clear

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // -------------------------------------------------------------------
            // 1. Extract the existing XMP packet (if any) into a MemoryStream
            // -------------------------------------------------------------------
            MemoryStream xmpStream = new MemoryStream();
            try
            {
                doc.GetXmpMetadata(xmpStream);
            }
            catch (Exception ex)
            {
                // Some older versions throw if no XMP exists – treat as empty packet
                Console.WriteLine($"Warning: unable to read XMP metadata – treating as empty. Details: {ex.Message}");
            }

            // If the stream is empty, there is nothing to clear – just save the document.
            if (xmpStream.Length == 0)
            {
                doc.Save(outputPath);
                Console.WriteLine($"No XMP metadata found. Saved original PDF to '{outputPath}'.");
                return;
            }

            // Reset position for reading
            xmpStream.Position = 0;
            string xmpXml = new StreamReader(xmpStream).ReadToEnd();

            // -------------------------------------------------------------------
            // 2. Load the XMP packet as XML and remove custom entries that use the
            //    target namespace prefix (e.g., myNs:SomeKey).
            // -------------------------------------------------------------------
            XDocument xmpDoc = XDocument.Parse(xmpXml.Trim('\0', '\uFEFF', ' ', '\r', '\n'));

            // Find the namespace URI that corresponds to the target prefix (if declared)
            XAttribute nsDeclaration = xmpDoc.Root.Attributes()
                                            .FirstOrDefault(a => a.IsNamespaceDeclaration && a.Name.LocalName == targetPrefix);
            if (nsDeclaration != null)
            {
                string nsUri = nsDeclaration.Value;

                // Collect all elements that belong to this namespace
                List<XElement> elementsToRemove = xmpDoc.Descendants()
                                                        .Where(e => e.Name.NamespaceName == nsUri)
                                                        .ToList();
                foreach (XElement el in elementsToRemove)
                {
                    el.Remove();
                }

                // If no more elements use the namespace, remove the declaration itself
                bool stillUsed = xmpDoc.Descendants().Any(e => e.Name.NamespaceName == nsUri);
                if (!stillUsed)
                {
                    nsDeclaration.Remove();
                }
            }
            else
            {
                // No explicit namespace declaration – fall back to a simple string‑based
                // removal of elements whose qualified name starts with the prefix.
                List<XElement> elementsToRemove = xmpDoc.Descendants()
                                                        .Where(e => e.Name.ToString().StartsWith(targetPrefix + ":", StringComparison.Ordinal))
                                                        .ToList();
                foreach (XElement el in elementsToRemove)
                {
                    el.Remove();
                }
            }

            // -------------------------------------------------------------------
            // 3. Write the cleaned XMP packet back to the PDF
            // -------------------------------------------------------------------
            string cleanedXml = xmpDoc.Declaration != null ? xmpDoc.Declaration + xmpDoc.ToString() : xmpDoc.ToString();
            byte[] cleanedBytes = System.Text.Encoding.UTF8.GetBytes(cleanedXml);
            using (MemoryStream cleanedStream = new MemoryStream(cleanedBytes))
            {
                doc.SetXmpMetadata(cleanedStream);
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Custom XMP entries with prefix \"{targetPrefix}\" cleared. Saved to '{outputPath}'.");
    }
}
