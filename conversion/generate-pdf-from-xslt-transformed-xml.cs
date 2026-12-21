// Transform XML with XSLT and Convert to PDF using Aspose.Pdf
//
// Demonstrates how to apply an XSLT stylesheet to an XML file, then load the transformed XML into
// an Aspose.Pdf Document and save it as a PDF.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using System.Xml;
using System.Xml.Xsl;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string sourceXmlPath = "source.xml";
        const string xsltPath = "transform.xslt";
        const string transformedXmlPath = "transformed.xml";
        const string outputPdfPath = "output.pdf";

        // Verify that the required files exist
        if (!File.Exists(sourceXmlPath))
        {
            Console.Error.WriteLine($"Source XML not found: {sourceXmlPath}");
            return;
        }
        if (!File.Exists(xsltPath))
        {
            Console.Error.WriteLine($"XSLT stylesheet not found: {xsltPath}");
            return;
        }

        // -------------------------------------------------
        // Transform the source XML using the XSLT stylesheet
        // -------------------------------------------------
        try
        {
            XslCompiledTransform xslt = new XslCompiledTransform();
            xslt.Load(xsltPath);

            using (XmlReader sourceReader = XmlReader.Create(sourceXmlPath))
            using (XmlWriter resultWriter = XmlWriter.Create(transformedXmlPath, xslt.OutputSettings))
            {
                xslt.Transform(sourceReader, resultWriter);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"XSLT transformation failed: {ex.Message}");
            return;
        }

        // -------------------------------------------------
        // Load the transformed XML into an Aspose.Pdf Document
        // -------------------------------------------------
        try
        {
            // XmlLoadOptions tells Aspose.Pdf to interpret the input as XML
            XmlLoadOptions loadOptions = new XmlLoadOptions();

            using (Document pdfDoc = new Document(transformedXmlPath, loadOptions))
            {
                // Save the document as a PDF file
                pdfDoc.Save(outputPdfPath);
            }

            Console.WriteLine($"PDF successfully saved to '{outputPdfPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"PDF creation failed: {ex.Message}");
        }
        finally
        {
            // Optional cleanup of the intermediate XML file
            if (File.Exists(transformedXmlPath))
            {
                try { File.Delete(transformedXmlPath); } catch { }
            }
        }
    }
}