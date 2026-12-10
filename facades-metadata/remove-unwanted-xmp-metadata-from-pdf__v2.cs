// Remove Unwanted XMP Metadata from PDF
//
// Shows how to bind a PDF, delete specific XMP properties, validate the remaining XMP packet, and
// save the modified document using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.IO;
using System.Xml.Linq;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Bind the XMP metadata facade to the PDF file
            using (PdfXmpMetadata xmp = new PdfXmpMetadata())
            {
                xmp.BindPdf(inputPath);

                // Unwanted XMP property names (prefix:localName)
                string[] unwantedProperties = { "dc:creator", "xmp:CreateDate", "pdf:Producer" };
                foreach (string prop in unwantedProperties)
                {
                    // Remove the property only if it exists
                    if (xmp.Contains(prop))
                    {
                        xmp.Remove(prop);
                    }
                }

                // Simple validation: try to parse the raw XMP packet as XML
                bool isValid = false;
                try
                {
                    byte[] packet = xmp.GetXmpMetadata();
                    // Trim possible null‑bytes that Aspose may pad
                    string xml = System.Text.Encoding.UTF8.GetString(packet).Trim('\0', '﻿', ' ', '\r', '\n');
                    XDocument.Parse(xml);
                    isValid = true;
                }
                catch (Exception parseEx)
                {
                    Console.Error.WriteLine($"XMP validation failed: {parseEx.Message}");
                }
                Console.WriteLine($"XMP metadata valid: {isValid}");

                // Save the modified PDF
                xmp.Save(outputPath);
                xmp.Close();
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
